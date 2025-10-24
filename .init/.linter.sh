#!/bin/bash
cd /home/kavia/workspace/code-generation/microsoft-graph-call-and-meeting-assistant-23341-23350/calls_online_meetings_bot_backend
dotnet build --no-restore -v quiet -nologo -consoleloggerparameters:NoSummary /p:TreatWarningsAsErrors=false
LINT_EXIT_CODE=$?
if [ $LINT_EXIT_CODE -ne 0 ]; then
  exit 1
fi

