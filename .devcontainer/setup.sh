#!/bin/bash
set -e

# A failed optional step does not stop the setup. Each one records its failure here, and the
# summary at the end lists every failure, so that it does not scroll away unseen.
FAILURES=()
warn() {
    echo "Warning: $1"
    FAILURES+=("$1")
}

echo "Starting setup..."

mkdir -p ~/.local/bin

# Avoid Git ownership warnings without changing ownership of host bind mounts.
git config --global --add safe.directory "$PWD"

# Claude Code state (credentials, settings, plugins, '.claude.json') lives in a named volume
# (see devcontainer.json mounts). A freshly created volume is root-owned.
sudo mkdir -p /home/vscode/.claude
sudo chown -R vscode:vscode /home/vscode/.claude

# The worktrees directory is backed by a named volume (see devcontainer.json mounts) so git
# worktrees created under it persist across rebuilds.
sudo mkdir -p /home/vscode/worktrees
sudo chown vscode:vscode /home/vscode/worktrees

# Install Claude Code CLI via the native installer
echo "Installing Claude Code..."
curl -fsSL https://claude.ai/install.sh | bash || warn "Claude Code installer failed."

# Install csharp-ls for C# language server support.
# Pinned: from 0.29.0, csharp-ls ships only a net11.0 build, which the .NET 10 SDK in the base image
# cannot install ("Settings file 'DotnetToolSettings.xml' was not found in the package").
# 0.28.0 is the last release that targets net10.0. Lift the pin when the base image moves to .NET 11.
CSHARP_LS_VER=0.28.0
echo "Installing csharp-ls..."
if dotnet tool list --global | grep -q '^csharp-ls '; then
    dotnet tool update --global csharp-ls --version $CSHARP_LS_VER --allow-downgrade || warn "dotnet tool install csharp-ls failed."
else
    dotnet tool install --global csharp-ls --version $CSHARP_LS_VER || warn "dotnet tool install csharp-ls failed."
fi

# Restore the repo's local .NET tools from .config/dotnet-tools.json, if it has any.
if [ -f .config/dotnet-tools.json ] || [ -f dotnet-tools.json ]; then
    echo "Restoring local .NET tools..."
    dotnet tool restore || warn "dotnet tool restore failed."
fi

cat << EOF

**********************

GETTING STARTED TIPS:

A custom terminal profile has been added for convenience. It can be accessed via the terminal dropdown menu.
The Claude Code profile starts with its automatic permission mode enabled:

Claude Code        : claude --permission-mode auto

**********************

EOF

# Print the result last, after the tips, so that it is the last thing on screen. A non-zero exit
# makes VS Code report that the postCreateCommand failed.
if [ ${#FAILURES[@]} -gt 0 ]; then
    echo "SETUP INCOMPLETE. These steps failed:"
    printf '  - %s\n' "${FAILURES[@]}"
    echo
    echo "Fix the cause, then run 'bash .devcontainer/setup.sh' again, or rebuild the container."
    exit 1
fi

echo "Setup complete."
