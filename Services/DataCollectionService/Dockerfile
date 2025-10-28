# Using multi stage 

# build
FROM mcr.microsoft.com/dotnet/sdk:8.0 as buildProj
WORKDIR /app # define the workdir
COPY . . # copy all
RUN dotnet restore
RUN dotnet publish -c Release -o output

# run
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=buildProj /app/output .
ENV ASPNETCORE_URLS=http://*:80
CMD dotnet DataCollectionService.dll

