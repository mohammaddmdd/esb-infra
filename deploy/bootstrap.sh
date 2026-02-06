network:
	podman network inspect esb-network || podman network create esb-network

infra: network
	podman compose -f docker-compose.infrastracture up -d

services: network
	podman compose -f docker-compose.service.yml up -d

up: infra services
