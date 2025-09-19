#!/bin/bash

echo "🧹 Cleaning up F1 Workshop resources..."

# Delete Helm release
helm uninstall f1-workshop -n f1-workshop 2>/dev/null || true

# Delete Kubernetes resources
kubectl delete namespace f1-workshop 2>/dev/null || true

# Stop and remove Docker Compose
docker-compose down -v 2>/dev/null || true

echo "✅ Cleanup completed!"