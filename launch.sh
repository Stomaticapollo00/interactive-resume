#!/bin/bash

# Find Root Directory
ROOT_DIR="$(cd "$(dirname "$0")" && pwd)"

# Clear Previous Logs
: > "$ROOT_DIR/logs/backend.log"
: > "$ROOT_DIR/logs/frontend.log"

# Start Backend Server
echo "Starting Backend Server..."
(
    cd backend/ResumeApi || exit 1
    dotnet run > "$ROOT_DIR/logs/backend.log" 2>&1
) &
echo "Backend Server Initiated."

sleep 2

# Start Frontend Server
echo "Starting Frontend Server..."
(
    cd frontend || exit 1
    python3 -m http.server 8888 > "$ROOT_DIR/logs/frontend.log" 2>&1
) &
echo "Frontend Server Initiated."

# Wait for User Input to Close Servers
wait