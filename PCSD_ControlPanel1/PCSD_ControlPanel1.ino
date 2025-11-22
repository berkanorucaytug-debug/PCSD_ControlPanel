#include <ESP8266WiFi.h>
#include <WebSocketsServer.h>
#include <LiquidCrystal.h>
#include <ArduinoJson.h>

LiquidCrystal lcd(D1, D2, D5, D6, D7, D3);

const char* ssid = "HarmoniaTeam";
const char* password = "HarmoniaTeam";

IPAddress local_IP(192, 168, 1, 50);
IPAddress gateway(192, 168, 1, 1);
IPAddress subnet(255, 255, 255, 0);

WebSocketsServer webSocket = WebSocketsServer(81);

String page1 = "CPU --C --%";
String page2 = "GPU --C --%";
String page3 = "RAM --% ----MB";

uint8_t page = 0;
unsigned long lastSwitch = 0;

void webSocketEvent(uint8_t num, WStype_t type, uint8_t * payload, size_t length)
{
    switch (type)
    {
        case WStype_CONNECTED:
            Serial.println(">>> PC bağlandı!");
            break;

        case WStype_DISCONNECTED:
            Serial.println(">>> PC bağlantısı kesildi!");
            break;

        case WStype_TEXT:
            Serial.print(">>> Veri geldi: ");
            Serial.println((char*)payload);

            StaticJsonDocument<512> doc;
            if (deserializeJson(doc, payload)) {
                Serial.println("JSON ERROR!!!");
                return;
            }

            int cpuT = doc["cpu"]["temperature"] | 0;
            int cpuU = doc["cpu"]["usage"] | 0;
            int gpuT = doc["gpu"]["temperature"] | 0;
            int gpuU = doc["gpu"]["usage"] | 0;
            int ramL = doc["ram"]["load"] | 0;
            int ramU = doc["ram"]["usedMb"] | 0;

            Serial.printf("CPU: %dC %d%%\n", cpuT, cpuU);
            Serial.printf("GPU: %dC %d%%\n", gpuT, gpuU);
            Serial.printf("RAM: %d%% %dMB\n", ramL, ramU);

            page1 = "CPU " + String(cpuT) + "C " + String(cpuU) + "%";
            page2 = "GPU " + String(gpuT) + "C " + String(gpuU) + "%";

            String ramStr = String(ramU);
            if (ramStr.length() > 5)
                ramStr = ramStr.substring(0, 5);

            page3 = "RAM " + String(ramL) + "% " + ramStr + "MB";
            break;
    }
}

void showPage()
{
    lcd.clear();

    if (page == 0) lcd.print(page1);
    else if (page == 1) lcd.print(page2);
    else if (page == 2) lcd.print(page3);

    Serial.print("Gösterilen sayfa: ");
    Serial.println(page);
}

void setup()
{
    Serial.begin(9600);
    Serial.println("ESP başlatılıyor...");

    lcd.begin(16, 2);
    lcd.print("Baglaniyor...");

    WiFi.mode(WIFI_STA);
    WiFi.config(local_IP, gateway, subnet);
    WiFi.begin(ssid, password);

    while (WiFi.status() != WL_CONNECTED) {
        delay(200);
        Serial.print(".");
    }

    Serial.println("\nWiFi bağlı!");
    Serial.print("IP: ");
    Serial.println(WiFi.localIP());

    webSocket.begin();
    webSocket.onEvent(webSocketEvent);

    lcd.clear();
    lcd.print("Hazir!");
    Serial.println("LCD hazır!");
}

void loop()
{
    webSocket.loop();

    if (millis() - lastSwitch > 2000)
    {
        page++;
        if (page > 2) page = 0;

        showPage();
        lastSwitch = millis();
    }
}
