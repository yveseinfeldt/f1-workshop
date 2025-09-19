#!/bin/bash

echo "🚀 Deploying F1 Workshop to Kubernetes..."

# Create namespace
kubectl apply -f k8s/namespace.yaml

# Deploy PostgreSQL
echo "Deploying PostgreSQL..."
kubectl apply -f k8s/postgres-secret.yaml
kubectl apply -f k8s/postgres-configmap.yaml
kubectl apply -f k8s/postgres-pvc.yaml
kubectl apply -f k8s/postgres-deployment.yaml
kubectl apply -f k8s/postgres-service.yaml

# Wait for PostgreSQL to be ready
echo "Waiting for PostgreSQL to be ready..."
kubectl wait --for=condition=available --timeout=300s deployment/postgres -n f1-workshop

# Deploy API
echo "Deploying F1 API..."
kubectl apply -f k8s/api-configmap.yaml
kubectl apply -f k8s/api-deployment.yaml
kubectl apply -f k8s/api-service.yaml

# Wait for API to be ready
echo "Waiting for F1 API to be ready..."
kubectl wait --for=condition=available --timeout=300s deployment/f1-api -n f1-workshop

# Deploy Frontend
echo "Deploying F1 Frontend..."
kubectl apply -f k8s/frontend-configmap.yaml
kubectl apply -f k8s/frontend-deployment.yaml
kubectl apply -f k8s/frontend-service.yaml

# Wait for Frontend to be ready
echo "Waiting for F1 Frontend to be ready..."
kubectl wait --for=condition=available --timeout=300s deployment/f1-frontend -n f1-workshop

echo "✅ Deployment completed!"
echo ""
echo "To access the application:"
echo "  kubectl port-forward service/f1-frontend-service 8080:80 -n f1-workshop"
echo "  Then open: http://localhost:8080"