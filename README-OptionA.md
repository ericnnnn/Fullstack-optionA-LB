# Option A: Dual LoadBalancer + CORS + Runtime API Base

## Steps
1) Deploy backend
```bash
kubectl apply -f backend/k8s-backend.yaml
kubectl get svc backend-svc -w   # wait for EXTERNAL-IP
```
Record: `BACKEND_EXTERNAL_IP`

2) Set FRONTEND env.js (or edit file)
- Edit `frontend/env.js`: `window.__API_BASE__ = "http://BACKEND_EXTERNAL_IP:8080";`

3) Deploy frontend
```bash
kubectl apply -f frontend/k8s-frontend.yaml
kubectl get svc frontend-svc -w   # wait for EXTERNAL-IP
```
Record: `FRONTEND_EXTERNAL_IP`

4) Update backend CORS
- Edit `backend/k8s-backend.yaml` -> `FRONTEND_ORIGIN` to `http://FRONTEND_EXTERNAL_IP`
- Apply again:
```bash
kubectl apply -f backend/k8s-backend.yaml
```

5) Done
- Frontend: `http://FRONTEND_EXTERNAL_IP`
- API: `http://BACKEND_EXTERNAL_IP:8080/api/...`

## Notes
- For HTTPS, terminate TLS at each service (NGINX & Kestrel) or use cloud LB certs.
- You can override `env.js` by mounting a ConfigMap to `/usr/share/nginx/html/env.js`.