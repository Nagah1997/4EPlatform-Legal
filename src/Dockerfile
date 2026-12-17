FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /source
COPY . .

RUN dotnet restore API/4EPlatform-Legal-API/4EPlatform_Legal_API.csproj
RUN dotnet restore Core/4EPlatform.Application/4EPlatform.Application.csproj
RUN dotnet restore Core/4EPlatform.Domain/4EPlatform.Domain.csproj
RUN dotnet restore Core/4EPlatForm.Infrastrucure/4EPlatForm.Infrastrucure.csproj

RUN dotnet publish API/4EPlatform-Legal-API/4EPlatform_Legal_API.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app/publish

ENV DEBIAN_FRONTEND=noninteractive

RUN apt-get update && \
    apt-get install -y --no-install-recommends \
        wget \
        curl \
        gnupg \
        ca-certificates \
        fonts-liberation \
        fonts-noto-core \
        fonts-noto-ui-core \
        fontconfig \
        libasound2 \
        libatk-bridge2.0-0 \
        libatk1.0-0 \
        libcups2 \
        libdrm2 \
        libgbm1 \
        libglib2.0-0 \
        libgtk-3-0 \
        libnspr4 \
        libnss3 \
        libu2f-udev \
        libvulkan1 \
        libx11-6 \
        libx11-xcb1 \
        libxcb1 \
        libxcomposite1 \
        libxdamage1 \
        libxext6 \
        libxfixes3 \
        libxrandr2 \
        libxrender1 \
        libxshmfence1 \
        libxss1 \
        libxtst6 \
        xdg-utils \
    && rm -rf /var/lib/apt/lists/*

# Install Google Chrome Stable
RUN wget -q -O - https://dl.google.com/linux/linux_signing_key.pub \
    | gpg --dearmor -o /usr/share/keyrings/google-linux.gpg && \
    echo "deb [arch=amd64 signed-by=/usr/share/keyrings/google-linux.gpg] http://dl.google.com/linux/chrome/deb/ stable main" \
    > /etc/apt/sources.list.d/google.list && \
    apt-get update && \
    apt-get install -y google-chrome-stable && \
    rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish .

COPY Core/4EPlatform.Application/Fonts /app/publish/Fonts

RUN groupadd -r -g 1500 chromeuser && \
    useradd -r -u 1500 -g chromeuser -G audio,video chromeuser && \
    mkdir -p /home/chromeuser/.cache && \
    mkdir -p /home/chromeuser/.config && \
    mkdir -p /home/chromeuser/Downloads && \
    mkdir -p /tmp/runtime-chrome && \
    mkdir -p /app/publish/wwwroot/Uploads && \
    chown -R chromeuser:chromeuser /home/chromeuser && \
    chown -R chromeuser:chromeuser /tmp/runtime-chrome && \
    chmod 700 /tmp/runtime-chrome && \
    chown -R chromeuser:chromeuser /app && \
    chmod -R 775 /app/publish/wwwroot/Uploads

ENV HOME=/home/chromeuser
ENV XDG_CACHE_HOME=/home/chromeuser/.cache
ENV XDG_CONFIG_HOME=/home/chromeuser/.config

ENV XDG_RUNTIME_DIR=/tmp/runtime-chrome

ENV PUPPETEER_SKIP_CHROMIUM_DOWNLOAD=true
ENV PUPPETEER_EXECUTABLE_PATH=/usr/bin/google-chrome
ENV DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false

#USER chromeuser

ENTRYPOINT ["dotnet", "4EPlatform_Legal_API.dll"]