#!/usr/bin/env bash
set -e
cd "$(dirname "$0")/../BackendServer"
npm install
node src/server.js
