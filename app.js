// 3D Dünya ve El Takibi Uygulaması

// Global değişkenler
let scene, camera, renderer, world;
let hands;
let isHandDetected = false;
let lastHandPosition = { x: 0, y: 0 };
let lastZoomDistance = 0;
let currentZoom = 5;
let targetRotationX = 0;
let targetRotationY = 0;
let currentRotationX = 0;
let currentRotationY = 0;
const rotationSmoothing = 0.1; // Smoothing faktörü

// Three.js sahne oluşturma
function initThreeJS() {
    // Sahne
    scene = new THREE.Scene();
    scene.background = new THREE.Color(0x000011);

    // Kamera
    camera = new THREE.PerspectiveCamera(
        75,
        window.innerWidth / window.innerHeight,
        0.1,
        1000
    );
    camera.position.set(0, 0, currentZoom);

    // Renderer
    renderer = new THREE.WebGLRenderer({ antialias: true });
    renderer.setSize(window.innerWidth, window.innerHeight);
    renderer.shadowMap.enabled = true;
    document.getElementById('canvas-container').appendChild(renderer.domElement);

    // Işıklandırma
    const ambientLight = new THREE.AmbientLight(0x404040, 0.6);
    scene.add(ambientLight);

    const directionalLight = new THREE.DirectionalLight(0xffffff, 0.8);
    directionalLight.position.set(5, 5, 5);
    directionalLight.castShadow = true;
    scene.add(directionalLight);

    // 3D Dünya (Küre) oluştur
    createWorld();

    // Pencere boyutu değişikliği
    window.addEventListener('resize', onWindowResize);
}

// 3D Dünya küresi oluştur
function createWorld() {
    const geometry = new THREE.SphereGeometry(2, 64, 64);
    
    // Dünya texture'ı için (basit renkli versiyon)
    const material = new THREE.MeshPhongMaterial({
        color: 0x4a90e2,
        emissive: 0x072534,
        shininess: 100
    });

    world = new THREE.Mesh(geometry, material);
    world.castShadow = true;
    world.receiveShadow = true;
    scene.add(world);

    // Yıldızlar ekle
    addStars();
}

// Yıldızlar ekle
function addStars() {
    const starsGeometry = new THREE.BufferGeometry();
    const starsMaterial = new THREE.PointsMaterial({ color: 0xffffff, size: 0.1 });

    const starsVertices = [];
    for (let i = 0; i < 10000; i++) {
        const x = (Math.random() - 0.5) * 2000;
        const y = (Math.random() - 0.5) * 2000;
        const z = (Math.random() - 0.5) * 2000;
        starsVertices.push(x, y, z);
    }

    starsGeometry.setAttribute('position', new THREE.Float32BufferAttribute(starsVertices, 3));
    const stars = new THREE.Points(starsGeometry, starsMaterial);
    scene.add(stars);
}

// MediaPipe Hands başlatma
function initMediaPipe() {
    const videoElement = document.getElementById('webcam-video');
    
    // Webcam erişimi
    navigator.mediaDevices.getUserMedia({ 
        video: { 
            width: 640, 
            height: 480,
            facingMode: 'user'
        } 
    })
    .then((stream) => {
        videoElement.srcObject = stream;
        videoElement.addEventListener('loadeddata', () => {
            startHandTracking();
        });
        updateStatus('Kamera bağlandı, el takibi başlatılıyor...');
    })
    .catch((err) => {
        console.error('Kamera erişim hatası:', err);
        updateStatus('Kamera erişim hatası: ' + err.message);
    });
}

// El takibini başlat
function startHandTracking() {
    const videoElement = document.getElementById('webcam-video');
    
    hands = new Hands({
        locateFile: (file) => {
            return `https://cdn.jsdelivr.net/npm/@mediapipe/hands/${file}`;
        }
    });

    hands.setOptions({
        maxNumHands: 2,
        modelComplexity: 1,
        minDetectionConfidence: 0.7,
        minTrackingConfidence: 0.5
    });

    hands.onResults(onHandResults);

    // Webcam başlat
    const camera = new Camera(videoElement, {
        onFrame: async () => {
            await hands.send({ image: videoElement });
        },
        width: 640,
        height: 480
    });

    camera.start();
    updateStatus('El takibi aktif, el gösterin...');
}

// El tespit sonuçları
function onHandResults(results) {
    const videoElement = document.getElementById('webcam-video');
    
    if (results.multiHandLandmarks && results.multiHandLandmarks.length > 0) {
        isHandDetected = true;
        updateStatus('El tespit edildi!');

        // İlk elin pozisyonunu al (işaret parmağı ucu)
        const hand = results.multiHandLandmarks[0];
        const indexFinger = hand[8]; // İşaret parmağı ucu

        // Normalize pozisyon (0-1 arası)
        const handX = indexFinger.x;
        const handY = indexFinger.y;

        // Kamera kontrolü
        controlCamera(handX, handY, results.multiHandLandmarks);

        lastHandPosition = { x: handX, y: handY };
    } else {
        isHandDetected = false;
        updateStatus('El tespit edilmedi');
    }
}

// Kamera kontrolü
function controlCamera(handX, handY, allHands) {
    if (!world) return;

    // Sağa/Sola rotasyon (handX kullanarak)
    // 0 = sol, 1 = sağ
    // Daha geniş bir rotasyon aralığı için
    targetRotationY = (handX - 0.5) * Math.PI * 3; // -1.5π ile 1.5π arası

    // Yukarı/Aşağı rotasyon (handY kullanarak)
    // 0 = üst, 1 = alt
    // Dikey rotasyonu sınırla (-π/2 ile π/2 arası)
    targetRotationX = (handY - 0.5) * Math.PI * 0.8; // -0.4π ile 0.4π arası

    // Zoom kontrolü (iki el arası mesafe)
    if (allHands.length >= 2) {
        const hand1 = allHands[0];
        const hand2 = allHands[1];
        
        // Her iki elin işaret parmağı ucu
        const finger1 = hand1[8];
        const finger2 = hand2[8];

        // Mesafe hesapla
        const dx = finger1.x - finger2.x;
        const dy = finger1.y - finger2.y;
        const distance = Math.sqrt(dx * dx + dy * dy);

        // Zoom değerini güncelle (mesafe arttıkça zoom out, azaldıkça zoom in)
        // Normalize et (0-1 arası, sonra 2-10 arası zoom değerine çevir)
        const normalizedDistance = Math.min(distance * 2.5, 1); // 0-1 arası
        const targetZoom = 2 + (normalizedDistance * 8); // 2-10 arası
        
        // Smooth zoom
        currentZoom += (targetZoom - currentZoom) * 0.1;

        lastZoomDistance = distance;
    } else if (allHands.length === 1) {
        // Tek el varsa, zoom'u sabit tut
    }

    // Kamerayı güncelle
    camera.position.z = currentZoom;
}

// Durum güncelleme
function updateStatus(message) {
    document.getElementById('status').textContent = message;
}

// Animasyon döngüsü
function animate() {
    requestAnimationFrame(animate);

    if (world) {
        if (isHandDetected) {
            // Smooth rotasyon (el tespit edildiğinde)
            currentRotationX += (targetRotationX - currentRotationX) * rotationSmoothing;
            currentRotationY += (targetRotationY - currentRotationY) * rotationSmoothing;
            
            world.rotation.x = currentRotationX;
            world.rotation.y = currentRotationY;
        } else {
            // Dünya otomatik dönüş (el tespit edilmediğinde)
            world.rotation.y += 0.005;
            // Smooth rotasyon değerlerini sıfırla
            currentRotationX = world.rotation.x;
            currentRotationY = world.rotation.y;
            targetRotationX = currentRotationX;
            targetRotationY = currentRotationY;
        }
    }

    renderer.render(scene, camera);
}

// Pencere boyutu değişikliği
function onWindowResize() {
    camera.aspect = window.innerWidth / window.innerHeight;
    camera.updateProjectionMatrix();
    renderer.setSize(window.innerWidth, window.innerHeight);
}

// Uygulamayı başlat
function init() {
    updateStatus('Başlatılıyor...');
    
    // Three.js'i başlat
    initThreeJS();
    
    // MediaPipe'i başlat
    setTimeout(() => {
        initMediaPipe();
        document.getElementById('loading').style.display = 'none';
    }, 500);
    
    // Animasyonu başlat
    animate();
}

// Sayfa yüklendiğinde başlat
window.addEventListener('load', init);

