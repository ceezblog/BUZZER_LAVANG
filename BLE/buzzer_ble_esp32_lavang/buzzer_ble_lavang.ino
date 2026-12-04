// using wemos d1 mini esp32 board
// TXD - GPIO1
// RXD - GPIO3
// LED - IO32


#include <BLEDevice.h>
#include <BLEServer.h>
#include <BLEUtils.h>
#include <BLE2902.h>

#define SERVICE_UUID "FFF1" // UART service UUID
#define CHARACTERISTIC_UUID_RX "FFF2"
#define CHARACTERISTIC_UUID_TX "FFF3"
#define BM_SEPARATOR 129 //

#define LED_ON()  digitalWrite(32, 1)
#define LED_OFF()  digitalWrite(32, 0)

BLEServer *pServer = NULL;
BLECharacteristic *pTxCharacteristic;
bool deviceConnected = false;

//uint8_t rxValue[512];

class MyServerCallbacks: public BLEServerCallbacks {
    void onConnect(BLEServer* pServer) {
      deviceConnected = true;
      LED_ON();
    };

    void onDisconnect(BLEServer* pServer) {
      deviceConnected = false;
      LED_OFF();
    }
};

class MyCallbacks: public BLECharacteristicCallbacks {
    void onWrite(BLECharacteristic *pCharacteristic) {
      String incomingData = pCharacteristic->getValue();
      if (incomingData.length() > 0) {
        // Forward data received from BLE to Hardware Serial (UART)
        for (int i = 0; i < incomingData.length(); i++) {
          Serial.write(incomingData[i]);
        }
      }
    }
};

void setup() {
  Serial.begin(115200);

  pinMode(32, OUTPUT);
  LED_ON();
  // Create the BLE Device
  BLEDevice::init("BUZZER_LAVANG");
  pServer = BLEDevice::createServer();
  pServer->setCallbacks(new MyServerCallbacks());
  BLEService *pService = pServer->createService(SERVICE_UUID);
  pTxCharacteristic = pService->createCharacteristic(CHARACTERISTIC_UUID_TX, BLECharacteristic::PROPERTY_NOTIFY );
  pTxCharacteristic->addDescriptor(new BLE2902());
  BLECharacteristic * pRxCharacteristic = pService->createCharacteristic(CHARACTERISTIC_UUID_RX, BLECharacteristic::PROPERTY_WRITE );
  pRxCharacteristic->setCallbacks(new MyCallbacks());

  pService->start();

  BLEAdvertising *pAdvertising = BLEDevice::getAdvertising();
  pAdvertising->addServiceUUID(SERVICE_UUID);
  pAdvertising->setScanResponse(true);
  pAdvertising->setMinPreferred(0x12);  // functions that help with iPhone connections issue
  pAdvertising->setMaxPreferred(0x24);
  BLEDevice::startAdvertising();
  
  delay(100);
  LED_OFF();
  //Serial.println("Waiting a client connection to notify...");
}


//ulong t, ot;
unsigned long tick;
unsigned long last_advertise_tick;
unsigned long last_data_available_tick;

struct BLE_MESSAGE {    // Structure declaration
  uint8_t len;          // length of the message
  uint8_t msg[250];      // message data, first char is msg_id, last char is separator
} ble_msg;

void loop() 
{
  // Maintaining connection
  if (!deviceConnected && (millis() - last_advertise_tick > 1000)) {
    LED_ON();
    pServer->getAdvertising()->stop(); // stop advertising  
    delay(50);
    pServer->getAdvertising()->start();; // restart advertising
    delay(20);
    LED_OFF();
    last_advertise_tick = millis();
  }

  // Collect data only
  while (Serial.available()) {
    uint8_t c = Serial.read();
    if ((ble_msg.len == 0 && c < BM_SEPARATOR) || (ble_msg.len > 0)) //start of message, otherwise discard corrupted data
    {
      ble_msg.msg[ble_msg.len] = c; // copy the data to the message
      ble_msg.len++;
    }
    last_data_available_tick = millis();
  }

  // Send data periodically or when buffer full, which buffer len = 4 bytes
  // Interval 5ms
  if (millis() - last_data_available_tick > 5) 
  {
    if (ble_msg.len > 3 && ble_msg.msg[ble_msg.len - 1] == BM_SEPARATOR) //only send out if last char is BM_SEPARATOR
    {
      //Serial.println(ble_msg.len);
      pTxCharacteristic->setValue(ble_msg.msg, ble_msg.len);
      pTxCharacteristic->notify();
      ble_msg.len = 0;
      for (int i = 0; i < 50; i++) {  // clear the buffer
        ble_msg.msg[i] = 0;
      }
    }
  }
}