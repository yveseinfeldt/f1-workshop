#!/bin/bash

echo "🏗️  Building Docker images for F1 Workshop..."

# Build API image
echo "Building F1 API image..."
cd backend/F1Api
docker build -t f1-api:latest .
cd ../..

# Build Frontend image
echo "Building F1 Frontend image..."
docker build -t f1-frontend:latest .

echo "✅ All images built successfully!"
echo ""
echo "Images created:"
echo "  - f1-api:latest"
echo "  - f1-frontend:latest"
echo ""
echo "To run with Docker Compose: docker-compose up -d"