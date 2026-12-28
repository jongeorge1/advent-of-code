#!/bin/pwsh

# Host-home bind mounts in devcontainer.json (such as the optional SSH key mount) resolve the
# host home directory as '${localEnv:HOME}${localEnv:USERPROFILE}', which gives the right path
# as long as only one of the two is set. Windows always sets USERPROFILE, so HOME is the
# anomaly here: Git Bash and msys set it, and VS Code inherits it when launched from such a
# shell, leaving both set and concatenating the two paths into an invalid one.
if ($env:HOME -and $env:USERPROFILE) {
    Write-Warning @"
Both HOME ($env:HOME) and USERPROFILE ($env:USERPROFILE) are set on this host.
The dev container resolves your home directory by concatenating the two, so it will
resolve any host-home bind mount under '$env:HOME$env:USERPROFILE', which does not exist.
To fix: clear HOME for the session VS Code is launched from, or launch VS Code from
somewhere other than a Git Bash / msys shell.
"@
}
