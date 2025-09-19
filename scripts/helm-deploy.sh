#!/bin/bash

echo "⛵ Deploying F1 Workshop using Helm..."

# Install or upgrade the Helm chart
helm upgrade --install f1-workshop ./helm/f1-workshop \
  --namespace f1-workshop \
  --create-namespace \
  --wait \
  --timeout=10m

echo "✅ Helm deployment completed!"
echo ""
echo "To access the application:"
echo "  kubectl port-forward service/f1-frontend-service 8080:80 -n f1-workshop"
echo "  Then open: http://localhost:8080"