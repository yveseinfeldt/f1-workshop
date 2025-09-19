# 🏎️ F1 Workshop - Container & Kubernetes Learning

A hands-on workshop demonstrating containerization and Kubernetes deployment through a Formula 1 car setup and lap time visualization application.

## 🎯 Workshop Objectives

Learn containerization and Kubernetes fundamentals by building and deploying a real application with:
- Docker containerization
- Kubernetes deployment
- Service communication
- Infrastructure as Code with Helm

## 🏗️ Architecture

```
Frontend (Svelte) ◄──► API (.NET) ◄──► PostgreSQL Database
                              │
                    OpenF1 API (External)
```

## 📋 Prerequisites

**Required Software:**
- Docker Desktop (v20.10+) with Kubernetes enabled
- kubectl (v1.25+)
- Helm (v3.10+)
- Git

**Verify Installation:**
```bash
docker --version
kubectl version --client
helm version
```

## 🚀 Workshop Steps

### Step 1: Clone and Setup (5 minutes)

```bash
git clone <your-repo-url>
cd f1-workshop
```

### Step 2: Local Development with Docker Compose (15 minutes)

Start all services locally:
```bash
docker-compose up -d --build
```

Access the application:
- Frontend: http://localhost:3000
- API: http://localhost:5000/api/carsetups

### Step 3: Build Container Images (10 minutes)

Build images for Kubernetes:
```bash
chmod +x scripts/build-images.sh
./scripts/build-images.sh
```

### Step 4: Deploy to Kubernetes (20 minutes)

Deploy using kubectl:
```bash
chmod +x scripts/k8s-deploy.sh
./scripts/k8s-deploy.sh
```

Access the application:
```bash
kubectl port-forward service/f1-frontend-service 8080:80 -n f1-workshop
# Open: http://localhost:8080
```

### Step 5: Deploy with Helm (15 minutes)

Clean previous deployment and use Helm:
```bash
kubectl delete namespace f1-workshop

chmod +x scripts/helm-deploy.sh
./scripts/helm-deploy.sh
```

Access via port-forward:
```bash
kubectl port-forward service/f1-frontend-service 8080:80 -n f1-workshop
```

### Step 6: Scaling and Management (10 minutes)

Scale the application:
```bash
kubectl scale deployment f1-api --replicas=3 -n f1-workshop
kubectl scale deployment f1-frontend --replicas=3 -n f1-workshop
```

Update with Helm:
```bash
helm upgrade f1-workshop ./helm/f1-workshop \
  --namespace f1-workshop \
  --set replicaCount.api=3 \
  --set replicaCount.frontend=3
```

### Step 7: Cleanup (5 minutes)

Remove all resources:
```bash
chmod +x scripts/cleanup.sh
./scripts/cleanup.sh
```

## 🎓 Key Learning Points

### Docker Concepts
- Multi-stage builds for optimized images
- Container networking and communication
- Environment-based configuration

### Kubernetes Fundamentals
- **Pods**: Smallest deployable units
- **Deployments**: Manage replicated pods
- **Services**: Network access to pods
- **ConfigMaps/Secrets**: Configuration management
- **Namespaces**: Resource isolation

### Key Commands
```bash
# View resources
kubectl get pods -n f1-workshop
kubectl get services -n f1-workshop
kubectl get deployments -n f1-workshop

# Debug issues
kubectl logs deployment/f1-api -n f1-workshop
kubectl describe pod <pod-name> -n f1-workshop

# Helm management
helm list -n f1-workshop
helm history f1-workshop -n f1-workshop
```

## 🔧 Troubleshooting

### Common Issues

**API Container Stops:**
```bash
docker-compose logs api
# Check database connection and environment variables
```

**Frontend Not Accessible:**
```bash
kubectl logs deployment/f1-frontend -n f1-workshop
kubectl describe service f1-frontend-service -n f1-workshop
```

**Database Connection Issues:**
```bash
kubectl exec -it deployment/postgres -n f1-workshop -- psql -U f1user -d f1workshop
```

**Port Already in Use:**
```bash
lsof -ti:5432 | xargs kill -9
```

## 📚 Next Steps

After completing the workshop:
- Explore Kubernetes Ingress for external access
- Add monitoring with Prometheus/Grafana
- Implement CI/CD pipelines
- Learn about service mesh (Istio)
- Dive into container security

## 🏆 Workshop Completion

You've successfully:
✅ Containerized a multi-service application  
✅ Deployed to Kubernetes  
✅ Used Helm for package management  
✅ Learned scaling and management  
✅ Gained troubleshooting skills  

**Take a screenshot of your running F1 dashboard to complete the workshop!**

---

*Happy Containerizing! 🐳⚓*