FROM mcr.microsoft.com/devcontainers/dotnet:2-10.0-noble

RUN apt-get update \
	&& DEBIAN_FRONTEND=noninteractive apt-get install --yes --no-install-recommends \
		libsox-fmt-pulse \
		sox \
	&& rm -rf /var/lib/apt/lists/*

# The projects target net9.0. The .NET 10 SDK in the base image builds them, but running them
# (and their tests and benchmarks) needs the .NET 9 runtime alongside it. Remove this when the
# projects move to net10.0.
RUN curl -fsSL https://dot.net/v1/dotnet-install.sh \
	| bash -s -- --channel 9.0 --runtime dotnet --install-dir "$(dirname "$(readlink -f "$(command -v dotnet)")")"
