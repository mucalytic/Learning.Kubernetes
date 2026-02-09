# Learning Kubernetes with .NET APIs

This is a very simple project to help complete beginners understand how to run two tiny .NET APIs inside Kubernetes locally.

- **Name.Api**: returns "Aaron" when you call it
- **Hello.Api**: calls Name.Api internally and returns "Hello Aaron!"

When everything is running you open your browser to http://localhost:30000 and see the message.

## Prerequisites (one-time setup)

You need these tools installed:

1. **Docker**  
   https://docs.docker.com/get-docker/  
   (Install Docker Desktop if on Windows/Mac; on Linux just `sudo apt install docker.io` or equivalent)

2. **kind** (Kubernetes IN Docker – runs a real Kubernetes cluster inside Docker)  
   https://kind.sigs.k8s.io/docs/user/quick-start/#installation  
   Quick install on Linux:
   curl -Lo ./kind https://kind.sigs.k8s.io/dl/v0.24.0/kind-linux-amd64
   chmod +x ./kind
   sudo mv ./kind /usr/local/bin/kind

3. **kubectl** (Kubernetes command-line tool)  
   https://kubernetes.io/docs/tasks/tools/  
   On Linux:
   curl -LO "https://dl.k8s.io/release/$(curl -L -s https://dl.k8s.io/release/stable.txt)/bin/linux/amd64/kubectl"
   chmod +x kubectl
   sudo mv kubectl /usr/local/bin/

4. **.NET SDK 10.0** (for building the projects if you change code)  
   https://dotnet.microsoft.com/download/dotnet/10.0

## Step-by-step: Get it running

### 1. Clone the repository
git clone <your-repo-url>

cd Learning.Kubernetes

### 2. Create the local Kubernetes cluster with kind
Use the pre-configured cluster file so NodePort services work on localhost:30000 automatically (no port-forward needed) and ingress is ready for later lessons.

kind create cluster --name k8s-course --config services/kind/cluster-config.yaml

This takes 1-3 minutes the first time. You will see "Creating cluster 'k8s-course' ... Done!"

### 3. Build the container images
The images must be built from the **root folder** of the repo because the Dockerfiles use full paths.

Build Hello.Api:
docker build -t hello-api:dev -f services/src/Hello.Api/Dockerfile .

Build Name.Api:
docker build -t name-api:dev -f services/src/Name.Api/Dockerfile .

Both commands should finish with something like "Successfully tagged name-api:dev".

### 4. Load the images into the kind cluster
Kind does not see your local Docker images automatically, so load them:

kind load docker-image hello-api:dev --name k8s-course

kind load docker-image name-api:dev --name k8s-course

### 5. Apply the Kubernetes manifests
This creates the namespace, deployments, and services:

kubectl apply -f services/k8s/namespace.yaml

kubectl apply -f services/k8s/hello-api.yaml

kubectl apply -f services/k8s/name-api.yaml

You should see messages like "namespace/services-demo created", "deployment.apps/hello-api created", etc.

### 6. Check everything is running
Watch the pods until they say 1/1 Running (usually 10-40 seconds):

kubectl get pods -n services-demo -w

You should see hello-api with TYPE=NodePort and PORT(S)=80:30000/TCP

### 7. Open in your browser
No port-forward needed! The cluster config maps NodePort 30000 directly to your localhost.

Go to this exact URL:

**http://localhost:30000**

You should see:

Hello Aaron!

(Refresh a few times if it takes a moment the first time; first request warms up the .NET JIT.)

Port 30001 and 30002 are also mapped if you add more NodePort services later.

## Troubleshooting

- Pods stuck in ImagePullBackOff / ErrImagePull?  
  Reload images: `kind load docker-image hello-api:dev --name k8s-course` (same for name-api)

- Connection refused on localhost:30000?  
  Confirm service uses NodePort 30000: `kubectl get svc hello-api -n services-demo`  
  Restart cluster if mappings lost: `kind delete cluster --name k8s-course && kind create cluster --name k8s-course --config kind/cluster-config.yaml`  
  Then rebuild/load/apply yamls again.

- Want to stop and clean up? `kind delete cluster --name k8s-course`

- Changed code? Delete deployment first: `kubectl delete deployment hello-api -n services-demo`, rebuild image, reload to kind, then re-apply yaml.

## Optional: Make changes and rebuild

1. Edit Program.cs in Hello.Api or Name.Api
2. Rebuild the affected image (from root folder)
3. Reload into kind
4. Delete and recreate the deployment:
   kubectl delete deployment hello-api -n services-demo
   kubectl apply -f services/k8s/hello-api.yaml

**Cluster recreation tip:**  
If you delete/recreate the cluster often (e.g. for ingress testing), the full setup is:
kind delete cluster --name k8s-course
kind create cluster --name k8s-course --config kind/cluster-config.yaml

Have fun learning Kubernetes!

If something breaks, share the output of `kubectl describe pod <pod-name> -n services-demo` for help.