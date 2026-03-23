MVC_PROJECT = src/exam_webs.Web.Mvc/exam_webs.Web.Mvc.csproj
MIGRATOR_PROJECT = src/exam_webs.Migrator/exam_webs.Migrator.csproj
EF_PROJECT = src/exam_webs.EntityFrameworkCore/exam_webs.EntityFrameworkCore.csproj

ARGS = $(filter-out $@,$(MAKECMDGOALS))

.PHONY: run dev migrator build clean restore

all: run

run:
	dotnet run --no-https --project $(MVC_PROJECT)
dev:
	dotnet watch run --no-https --project $(MVC_PROJECT)
database:
	dotnet run --project $(MIGRATOR_PROJECT)
migration:
	dotnet ef migrations add $(ARGS) --project $(EF_PROJECT) --startup-project $(MVC_PROJECT)
buildDev:
	dotnet build ${MVC_PROJECT} --no-restore
build:
	dotnet build
clean:
	dotnet clean
	find . -type d -name "obj" -exec rm -rf {} +
	find . -type d -name "bin" -exec rm -rf {} +
restore:
	dotnet restore

%:
	@:
