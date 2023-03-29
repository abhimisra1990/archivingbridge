# We are using the BCI internal dotnetcore image as base image.
FROM bcidockerregistry.azurecr.io/bci-base/ubuntu-dotnetcore:deps-20221108-rev1

# Update Ubuntu image
RUN apt-get -y update

# Install SMB support.
RUN apt-get -y install smbclient

WORKDIR /app

# Copy artifacts to app folder.
COPY --chown=$APP_USER_ID:$APP_GROUP_ID BuildArtifacts/. .

CMD ["dotnet", "Bosch.Nexeed.ArchivingBridge.Service.dll"]
#ENTRYPOINT ["dotnet", "Bosch.Nexeed.ArchivingBridge.Service.dll"]