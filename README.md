DevOps CI/CD + Kubernetes Projesi

Bu projede, ASP.NET Core tabanlı bir web uygulamasının Azure DevOps CI/CD Pipeline kullanılarak tam otomatik şekilde build edilmesi ve Docker Desktop Kubernetes ortamına deploy edilmesi amaçlanmıştır.

Proje kapsamında manuel deploy işlemi bulunmamaktadır. Tüm süreçler git push işlemi ile otomatik olarak tetiklenmektedir.

🧱 Kullanılan Teknolojiler

ASP.NET Core

Git & GitHub / Azure Repos

Azure DevOps CI/CD Pipeline

Self-hosted Agent (macOS)

Docker & Docker Desktop

Kubernetes (Docker Desktop Kubernetes)

⚙️ Mimari Genel Bakış

Bu projede aşağıdaki mimari uygulanmıştır:

Azure DevOps üzerinde tanımlı CI/CD Pipeline

Pipeline, kendi bilgisayarımda (macOS) çalışan self-hosted agent üzerinden çalışmaktadır

Docker image, pipeline sırasında local olarak build edilmektedir

Build edilen image, Docker Desktop Kubernetes cluster’ına otomatik olarak deploy edilmektedir

Docker Hub veya harici container registry kullanılmamaktadır

🔄 CI/CD Süreci 

Geliştirici tarafından Git repository’ye bir değişiklik yapılır

git push işlemi gerçekleştirilir

Azure DevOps Pipeline otomatik olarak tetiklenir (Individual CI)

Pipeline adımları:

Docker image build edilir

Kubernetes deployment ve service manifestleri uygulanır

Mevcut deployment otomatik olarak yeniden başlatılır

Uygulama Kubernetes Pod’u üzerinde çalışmaya başlar

Web uygulaması tarayıcı üzerinden erişilebilir hale gelir

➡️ Bu süreçte hiçbir manuel komut veya müdahale bulunmamaktadır

☸️ Kubernetes Yapılandırması

Cluster: Docker Desktop Kubernetes

Namespace: default

Deployment: aspnetapp

Service: aspnetapp-svc

Service Type: NodePort

Port: 30080 → 80

Web uygulamasına erişim:

http://localhost:30080

📂 Proje Dosya Yapısı
.
├── aspnetapp/              # ASP.NET Core uygulaması
├── Dockerfile              # Docker image build dosyası
├── deployment.yaml         # Kubernetes Deployment manifesti
├── service.yaml            # Kubernetes Service manifesti
├── azure-pipelines.yml     # Azure DevOps CI/CD Pipeline tanımı
├── README.md               # Proje dokümantasyonu

🧪 Pipeline Doğrulama

Pipeline’ın başarılı çalıştığı aşağıdaki şekilde doğrulanmaktadır:

Azure DevOps Pipeline run durumu: SUCCESS

Kubernetes Pod durumu: Running

Web uygulamasının tarayıcıda erişilebilir olması

Her git push sonrasında uygulamanın otomatik güncellenmesi

📝 Notlar

Pipeline, manuel olarak çalıştırılmamaktadır

Kubernetes deploy işlemleri pipeline tarafından otomatik yapılmaktadır

Proje, ders kapsamında istenen DevOps ve Kubernetes gereksinimlerini karşılamaktadır

👩‍💻 Geliştirici
Funda Serenlim