# BUZZER LOCK-OUT SYSTEM FOR GAME SHOW

### For XD La Vang

 + 1 host box
 + 20 buttons

![alt text](https://github.com/ceezblog/BUZZER_LAVANG/blob/main/buzzer-system.jpg "readme")

### Host box:
 + Mainboard STM32G070 dev board (fw:Mainboard/FW) + perfboard hat
 + 12v 10A PSU + C13 IEC Socket w/ switch
 + C-L-C filter board (perfboard) in case of noisy PSU
 + XL4015 buck module
 + AMS1117-3.3 module
 + 4x Expander board (pcb:PCBs/expander)
 + Reset button + LED PCB (perfboard)
 + JQ6500 voice module + LC filter for 5v + relay
 + Amp (pam8406) + 2-inch speakers
 + RF433 remote control module (use 12v variant)
 + BLE-TPT module (CH9141)
 + 20x GX12-4P socket <--> JST XH-4P plug
 + 3D printed case (BUZZER_LAVANG_fusion.f3d)

### Button box:
 + Red Metal Push Button Switch
 + LED strip 12v (1 segment - 3 LEDs)
 + GX12-4P socket
 + 3D printed case (base + light diffuser)
 + 1x terminated cable w/ GX12-4P plugs

<img src="https://github.com/ceezblog/BUZZER_LAVANG/blob/main/host%20draft.jpg" width="450" alt="host" /> <img src="https://github.com/ceezblog/BUZZER_LAVANG/blob/main/button%20draft.jpg" width="450" alt="button" />

### Wiring diagram:

![alt text](https://github.com/ceezblog/BUZZER_LAVANG/blob/main/buzzer%20sketch.jpg "sketch")

### Inside host:

![alt text](https://github.com/ceezblog/BUZZER_LAVANG/blob/main/host%20box.jpg "inside host")

### PC app:

![alt text](https://github.com/ceezblog/BUZZER_LAVANG/blob/main/pc%20app.png "pc app")

### Todo:

Build android app using MIT App Inventor
