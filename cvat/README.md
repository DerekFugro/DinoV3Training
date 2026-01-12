# CVAT Setup

CVAT is best run via Docker Compose.

## Installation
1. Download the official `docker-compose.yml`:
   ```powershell
   Invoke-WebRequest -Uri https://raw.githubusercontent.com/cvat-ai/cvat/develop/docker-compose.yml -OutFile docker-compose.yml
   Invoke-WebRequest -Uri https://raw.githubusercontent.com/cvat-ai/cvat/develop/docker-compose.dev.yml -OutFile docker-compose.dev.yml
   ```

2. Start CVAT:
   ```powershell
   docker-compose up -d
   ```

3. Create a superuser:
   ```powershell
   docker exec -it cvat_server bash -ic 'python3 ~/manage.py createsuperuser'
   ```

4. Access at `http://localhost:8080`
