FROM mcr.microsoft.com/devcontainers/dotnet:2-10.0-noble

RUN apt-get update \
	&& DEBIAN_FRONTEND=noninteractive apt-get install --yes --no-install-recommends \
		libsox-fmt-pulse \
		sox \
	&& rm -rf /var/lib/apt/lists/*
