ifeq ($(OS),Windows_NT)
GIT_BASH ?= $(or $(ProgramW6432),$(ProgramFiles))/Git/bin/bash.exe
SHELL := $(subst \,/,$(GIT_BASH))
.SHELLFLAGS := -ec
export MSYS_NO_PATHCONV := 1
else
SHELL := /bin/bash
endif

COMPOSE = docker compose --project-directory .deploy

.PHONY: install up down db test-unit

install:
	$(COMPOSE) up -d --build

up:
	$(COMPOSE) up -d --no-build

down:
	$(COMPOSE) down

# Solo las bases de datos, para arrancar la API desde el IDE. Para el contenedor api porque usa el mismo puerto.
db:
	$(COMPOSE) stop api
	$(COMPOSE) up -d --wait postgres redis

test-unit:
	dotnet test test/TravelingApp.UnitTest/TravelingApp.UnitTest.csproj
