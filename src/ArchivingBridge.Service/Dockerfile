# We are using the BCI internal dotnetcore image as base image.
FROM bcidockerregistry.azurecr.io/bci-base/ubuntu-dotnetcore:deps-20230310-rev1

# Switch to root user.
USER root

# Update Ubuntu image
RUN apt-get -y update

# Install SMB support.
RUN apt-get -y install smbclient

# Switch back to standard user.
USER $APP_USER_ID

WORKDIR /app

# Copy artifacts to app folder.
COPY --chown=$APP_USER_ID:$APP_GROUP_ID . /app

# Make the file executable
RUN chmod +x ./Bosch.Nexeed.ArchivingBridge.Service 
CMD ["./Bosch.Nexeed.ArchivingBridge.Service"]

#CMD ["dotnet", "Bosch.Nexeed.ArchivingBridge.Service"]
#ENTRYPOINT ["dotnet", "Bosch.Nexeed.ArchivingBridge.Service.dll"]