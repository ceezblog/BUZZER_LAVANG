/////////////////////////////////////////////////////////////////////////////////////
// BUZZER - LAVANG
// Main micro: STM32G070 LQFP64, 52 GPIOs, used 51 GPIO
// Date: 2026.10.25
// Author: Simon - ceezblog.com
//
// GPIO Pin configuration:
//
//  UART3 - D8 D9 - do not use, break out to dedicated header
//  BELL - A11 (Active High) / A10 - unused
//  BTN RESET- C7 A9
//  BTN DEMO - C6 A8
//
//  EXP_A - A15 C9 D1 D3 D5 B3 B5 B7 B9 C11 C13
//    BTN - A15 C9 D1 D3 D5
//    LED - B3 B5 B7 B9 C11
//    LED_PWR - C13
//
//  EXP_B - A12 C8 D0 D2 D4 D6 B4 B6 B8 C10 C12
//    BTN - A12 C8 D0 D2 D4
//    LED - D6 B4 B6 B8 C10
//    LED_PWR - C12
//
//  EXP_C - B14 B12 B10 B1 C5 A7 A5 A3 A1 C3 C1
//    BTN - B14 B12 B10 B1 C5
//    LED - A7 A5 A3 A1 C3
//    LED_PWR - C1
//
//  EXP_D - B15 B13 B11 B2 B0 C4 A6 A4 A2 A0 C2
//    BTN - B15 B13 B11 B2 B0
//    LED - C4 A6 A4 A2 A0
//    LED_PWR - C2
//
/////////////////////////////////////////////////////////////////////////////////////

#ifndef MYCODE_H_
#define MYCODE_H_

#include "main.h"
#include "hexchar.h"  // functions to manipulate number into hex

#define HIGH 1
#define LOW 0

#define ON 1
#define OFF 0

#define TRUE 1
#define FALSE 0

#define ENABLE 1
#define DISABLE 0

#define SUCCESS 1
#define FAIL 0

///////////////////////////////////////////////
// CONFIGURATION
#define DEMO_ENABLE
#define UART_DISABLE_NOT

///////////////////////////////////////////////



// to stop it from complaining
typedef uint8_t BOOL;
typedef uint8_t UCHAR;

extern TIM_HandleTypeDef htim17;
extern TIM_HandleTypeDef htim16;
extern TIM_HandleTypeDef htim15;
extern TIM_HandleTypeDef htim14;

extern UART_HandleTypeDef huart3;
extern DMA_HandleTypeDef hdma_usart3_rx;
extern DMA_HandleTypeDef hdma_usart3_tx;


// For convenience use
#define _HBLE &huart3
#define HBLE huart3

#define HBLE_DMA_RX hdma_usart3_rx
#define HBLE_DMA_TX hdma_usart3_tx
#define _HBLE_DMA_RX &hdma_usart3_rx
#define _HBLE_DMA_TX &hdma_usart3_tx

// Use this ticker to count time in while loop instead of HAL delay
#define TICKER TIM17->CNT
#define PING_CNT TIM16->CNT  // use this for keep alive message, PING

#define DEMO_CNT TIM15->CNT
#define DELAY_CNT TIM14->CNT  // use this for myDelay()

// Derived from stm32f0xx_hal_def.h       // Init DMA for uart
#define __BLE_LINKDMA_TX()  do{(_HBLE)->hdmatx = &(HBLE_DMA_TX); (HBLE_DMA_TX).Parent = (_HBLE);} while(0)
#define __BLE_LINKDMA_RX()  do{(_HBLE)->hdmarx = &(HBLE_DMA_RX); (HBLE_DMA_RX).Parent = (_HBLE);} while(0)

#define BLE_BUFFER_SIZE 4 // MSG_ID, DATA_1, DATA_2, BLE_MSG_SEPARATOR
#define BLE_MSG_LEN BLE_BUFFER_SIZE+1 // 1 extra padding at the end

#define BM_SEPARATOR 129 //or 0x81, to mark the end of one msg
// Reset: +RS , +CL, end with BM_SEPARATOR
// Last player pressed: V00 --> V18, end with BM_SEPARATOR = player #18 press last time before reset
// Enter demo:  M00, M01, M02, M03
// Set Light delay: L25 = 25s

static uint8_t led_delay = 10; //default 10 sec
volatile BOOL bResetDown = FALSE;
// Only use DMA for receiving
uint8_t BLE_Rx_buffer[BLE_BUFFER_SIZE + 1]; // 3 bytes for data, 1 byte for padding

// Macro for DMA transmission (non-block)
#define __BLE_DMA_SendByte(_byte_in_) HAL_UART_Transmit_DMA(_HBLE, &_byte_in_, 1)
#define __BLE_DMA_SendnByte(_byte_pt_in_, _byte_size_) HAL_UART_Transmit_DMA(_HBLE, _byte_pt_in_, _byte_size_)
#define __BLE_UART_DMA_STOP() HAL_UART_DMAStop(_HBLE)
#define __BLE_UART_DMA_START_RXBUFFER() HAL_UART_Receive_DMA(_HBLE, BLE_Rx_buffer, BLE_BUFFER_SIZE)

// Macros for read buttons and write out to LED

uint16_t btn_id[20] = {
    A_BTN1_Pin, A_BTN2_Pin, A_BTN3_Pin, A_BTN4_Pin, A_BTN5_Pin,
    B_BTN1_Pin, B_BTN2_Pin, B_BTN3_Pin, B_BTN4_Pin, B_BTN5_Pin,
    C_BTN1_Pin, C_BTN2_Pin, C_BTN3_Pin, C_BTN4_Pin, C_BTN5_Pin,
    D_BTN1_Pin, D_BTN2_Pin, D_BTN3_Pin, D_BTN4_Pin, D_BTN5_Pin
};
GPIO_TypeDef* btn_pt[20] = {
    A_BTN1_GPIO_Port, A_BTN2_GPIO_Port, A_BTN3_GPIO_Port, A_BTN4_GPIO_Port, A_BTN5_GPIO_Port,
    B_BTN1_GPIO_Port, B_BTN2_GPIO_Port, B_BTN3_GPIO_Port, B_BTN4_GPIO_Port, B_BTN5_GPIO_Port,
    C_BTN1_GPIO_Port, C_BTN2_GPIO_Port, C_BTN3_GPIO_Port, C_BTN4_GPIO_Port, C_BTN5_GPIO_Port,
    D_BTN1_GPIO_Port, D_BTN2_GPIO_Port, D_BTN3_GPIO_Port, D_BTN4_GPIO_Port, D_BTN5_GPIO_Port
};

uint16_t led_id[20] = {
    A_LED1_Pin, A_LED2_Pin, A_LED3_Pin, A_LED4_Pin, A_LED5_Pin,
    B_LED1_Pin, B_LED2_Pin, B_LED3_Pin, B_LED4_Pin, B_LED5_Pin,
    C_LED1_Pin, C_LED2_Pin, C_LED3_Pin, C_LED4_Pin, C_LED5_Pin,
    D_LED1_Pin, D_LED2_Pin, D_LED3_Pin, D_LED4_Pin, D_LED5_Pin};
GPIO_TypeDef* led_pt[20] = {
    A_LED1_GPIO_Port, A_LED2_GPIO_Port, A_LED3_GPIO_Port, A_LED4_GPIO_Port, A_LED5_GPIO_Port,
    B_LED1_GPIO_Port, B_LED2_GPIO_Port, B_LED3_GPIO_Port, B_LED4_GPIO_Port, B_LED5_GPIO_Port,
    C_LED1_GPIO_Port, C_LED2_GPIO_Port, C_LED3_GPIO_Port, C_LED4_GPIO_Port, C_LED5_GPIO_Port,
    D_LED1_GPIO_Port, D_LED2_GPIO_Port, D_LED3_GPIO_Port, D_LED4_GPIO_Port, D_LED5_GPIO_Port};


// Read button module A
#define Read_btn_A1() HAL_GPIO_ReadPin(A_BTN1_GPIO_Port, A_BTN1_Pin)
#define Read_btn_A2() HAL_GPIO_ReadPin(A_BTN2_GPIO_Port, A_BTN2_Pin)
#define Read_btn_A3() HAL_GPIO_ReadPin(A_BTN3_GPIO_Port, A_BTN3_Pin)
#define Read_btn_A4() HAL_GPIO_ReadPin(A_BTN4_GPIO_Port, A_BTN4_Pin)
#define Read_btn_A5() HAL_GPIO_ReadPin(A_BTN5_GPIO_Port, A_BTN5_Pin)

// Read button module A
#define Read_btn_B1() HAL_GPIO_ReadPin(B_BTN1_GPIO_Port, B_BTN1_Pin)
#define Read_btn_B2() HAL_GPIO_ReadPin(B_BTN2_GPIO_Port, B_BTN2_Pin)
#define Read_btn_B3() HAL_GPIO_ReadPin(B_BTN3_GPIO_Port, B_BTN3_Pin)
#define Read_btn_B4() HAL_GPIO_ReadPin(B_BTN4_GPIO_Port, B_BTN4_Pin)
#define Read_btn_B5() HAL_GPIO_ReadPin(B_BTN5_GPIO_Port, B_BTN5_Pin)

// Read button module A
#define Read_btn_C1() HAL_GPIO_ReadPin(C_BTN1_GPIO_Port, C_BTN1_Pin)
#define Read_btn_C2() HAL_GPIO_ReadPin(C_BTN2_GPIO_Port, C_BTN2_Pin)
#define Read_btn_C3() HAL_GPIO_ReadPin(C_BTN3_GPIO_Port, C_BTN3_Pin)
#define Read_btn_C4() HAL_GPIO_ReadPin(C_BTN4_GPIO_Port, C_BTN4_Pin)
#define Read_btn_C5() HAL_GPIO_ReadPin(C_BTN5_GPIO_Port, C_BTN5_Pin)

// Read button module A
#define Read_btn_D1() HAL_GPIO_ReadPin(D_BTN1_GPIO_Port, D_BTN1_Pin)
#define Read_btn_D2() HAL_GPIO_ReadPin(D_BTN2_GPIO_Port, D_BTN2_Pin)
#define Read_btn_D3() HAL_GPIO_ReadPin(D_BTN3_GPIO_Port, D_BTN3_Pin)
#define Read_btn_D4() HAL_GPIO_ReadPin(D_BTN4_GPIO_Port, D_BTN4_Pin)
#define Read_btn_D5() HAL_GPIO_ReadPin(D_BTN5_GPIO_Port, D_BTN5_Pin)

// Read button Reset + DEMO
#define Read_btn_Demo() HAL_GPIO_ReadPin(BTN_DEMO_GPIO_Port, BTN_DEMO_Pin)
#define Read_btn_Reset() HAL_GPIO_ReadPin(BTN_RESET_GPIO_Port, BTN_RESET_Pin)

// Write LED module A
#define Write_LED_A1(x) HAL_GPIO_WritePin(A_LED1_GPIO_Port, A_LED1_Pin, x)
#define Write_LED_A2(x) HAL_GPIO_WritePin(A_LED2_GPIO_Port, A_LED2_Pin, x)
#define Write_LED_A3(x) HAL_GPIO_WritePin(A_LED3_GPIO_Port, A_LED3_Pin, x)
#define Write_LED_A4(x) HAL_GPIO_WritePin(A_LED4_GPIO_Port, A_LED4_Pin, x)
#define Write_LED_A5(x) HAL_GPIO_WritePin(A_LED5_GPIO_Port, A_LED5_Pin, x)
#define Write_LED_AR(x) HAL_GPIO_WritePin(A_LEDR_GPIO_Port, A_LEDR_Pin, x)

// Write LED module B
#define Write_LED_B1(x) HAL_GPIO_WritePin(B_LED1_GPIO_Port, B_LED1_Pin, x)
#define Write_LED_B2(x) HAL_GPIO_WritePin(B_LED2_GPIO_Port, B_LED2_Pin, x)
#define Write_LED_B3(x) HAL_GPIO_WritePin(B_LED3_GPIO_Port, B_LED3_Pin, x)
#define Write_LED_B4(x) HAL_GPIO_WritePin(B_LED4_GPIO_Port, B_LED4_Pin, x)
#define Write_LED_B5(x) HAL_GPIO_WritePin(B_LED5_GPIO_Port, B_LED5_Pin, x)
#define Write_LED_BR(x) HAL_GPIO_WritePin(B_LEDR_GPIO_Port, B_LEDR_Pin, x)

// Write LED module C
#define Write_LED_C1(x) HAL_GPIO_WritePin(C_LED1_GPIO_Port, C_LED1_Pin, x)
#define Write_LED_C2(x) HAL_GPIO_WritePin(C_LED2_GPIO_Port, C_LED2_Pin, x)
#define Write_LED_C3(x) HAL_GPIO_WritePin(C_LED3_GPIO_Port, C_LED3_Pin, x)
#define Write_LED_C4(x) HAL_GPIO_WritePin(C_LED4_GPIO_Port, C_LED4_Pin, x)
#define Write_LED_C5(x) HAL_GPIO_WritePin(C_LED5_GPIO_Port, C_LED5_Pin, x)
#define Write_LED_CR(x) HAL_GPIO_WritePin(C_LEDR_GPIO_Port, C_LEDR_Pin, x)

// Write LED module D
#define Write_LED_D1(x) HAL_GPIO_WritePin(D_LED1_GPIO_Port, D_LED1_Pin, x)
#define Write_LED_D2(x) HAL_GPIO_WritePin(D_LED2_GPIO_Port, D_LED2_Pin, x)
#define Write_LED_D3(x) HAL_GPIO_WritePin(D_LED3_GPIO_Port, D_LED3_Pin, x)
#define Write_LED_D4(x) HAL_GPIO_WritePin(D_LED4_GPIO_Port, D_LED4_Pin, x)
#define Write_LED_D5(x) HAL_GPIO_WritePin(D_LED5_GPIO_Port, D_LED5_Pin, x)
#define Write_LED_DR(x) HAL_GPIO_WritePin(D_LEDR_GPIO_Port, D_LEDR_Pin, x)

// Write LED RESET + DEMO -- Only these two are LOW activated
#define Write_LED_RESET(x) HAL_GPIO_WritePin(LED_RESET_GPIO_Port, LED_RESET_Pin, x ) // active HIGH
#define Write_LED_DEMO(x) HAL_GPIO_WritePin(LED_DEMO_GPIO_Port, LED_DEMO_Pin, x ) // active HIGH

// WRITE OUT TO BELL
#define Write_BELL(x) HAL_GPIO_WritePin(RL_BELL_GPIO_Port, RL_BELL_Pin, x) // active HIGH


// just fill stuffs to meet 64bit or 1page of flash
// as STM32G0 writes in 64-bit "Double Words" or DWORD
typedef struct {
    uint16_t LED_delay_1s;
    uint16_t extra1;
    uint16_t extra2;
    uint8_t  extra3;
    uint8_t  check; //if 0xFF --> no data is written
} MySettingsTypeDef;


///////////////////////////////////////////
//Forward declaration
void BLE_SendBtnNo(uint8_t btn_no);
void BLE_SendDelaySetting();
void BLE_demo();
BOOL myDelay(uint16_t);
void BLE_CLearEnd();
void BLE_CLearStart();


void BLE_ByteSend(uint8_t data)
{
  HAL_UART_Transmit(_HBLE, &data, 1, 50); //timeout 50ms
}


#define RN4871_MAXPAYLOAD 20
void BLE_ByteArraySend(uint8_t* data)
{
  uint8_t i=0;
  while(i <= RN4871_MAXPAYLOAD && data[i]>0) //search for null
  {
    i++;
  }
  if (i>49) return; //overflow
  HAL_UART_Transmit(_HBLE, (uint8_t*)data, i, 50); //timeout 50ms
}

void BLE_nByteSend(uint8_t* data, uint8_t tsize)
{
  uint8_t i=0;
  while(i <= RN4871_MAXPAYLOAD && data[i]>0 && i<= tsize)  //search for null
  {
    i++;
  }
  if (i>49) return; //overflow
  HAL_UART_Transmit(_HBLE, (uint8_t*)data, i, 50); //timeout 50ms
}


// Point a struct pointer directly to the Flash Address
MySettingsTypeDef *app_settings = (MySettingsTypeDef*)0x0801F800;

// Access your data instantly anywhere in your code
void load_settings() {
  led_delay  = app_settings->LED_delay_1s;

  if (led_delay<1 || led_delay>60) led_delay = 10; //sanity check

  // Check if the flash is empty (Unprogrammed flash defaults to 0xFF)
  if (app_settings->check == 0xFF)
  {
    // load default values
    led_delay = 10;
  }
}


void Flash_Write()//sample
{
  HAL_FLASH_Unlock();  // Unlock Flash

  // Erase Page 63  //2KB per page, so 63 is the last page of 128KB flash
  FLASH_EraseInitTypeDef EraseInitStruct;
  EraseInitStruct.TypeErase = FLASH_TYPEERASE_PAGES;
  EraseInitStruct.Page = 63;
  EraseInitStruct.NbPages = 1;
  uint32_t PageError = 0;
  HAL_FLASHEx_Erase(&EraseInitStruct, &PageError);

  // Generate setting to write down
  MySettingsTypeDef newsettings;
  newsettings.LED_delay_1s = led_delay;
  newsettings.check = 1; //unprogrammed = 0xFF

  // Write Data to flash at location 0x0801F800 which is at page 63
  uint64_t my_data =  *(uint64_t*) &newsettings; // pointer cast
  HAL_FLASH_Program(FLASH_TYPEPROGRAM_DOUBLEWORD, 0x0801F800, my_data);

  HAL_FLASH_Lock(); // Lock Flash after done
}


// slower code for demo only
GPIO_PinState Read_Btn(uint8_t btn_no)
{
  if (btn_no < 1 || btn_no>20) return -1;
  btn_no--; //index start at 0
  return HAL_GPIO_ReadPin(btn_pt[btn_no], btn_id[btn_no]);
}

void Write_LED(uint8_t btn_no, BOOL stat)
{
  if (btn_no<1 || btn_no>20) return;
  btn_no--; //index start at 0

  HAL_GPIO_WritePin(led_pt[btn_no], led_id[btn_no], stat);
}


volatile uint8_t last_player;
volatile uint8_t demo_no; // cycling between demo1..demo3: 0, 1, 2, 3


// non-block function
//void BLE_DMA_nByteSend(uint8_t* data, uint8_t tsize)
//{
//  HAL_UART_Transmit_DMA(_HBLE, (uint8_t*)data, tsize);
//}


void _BLE_StartDMA_Receiving()
{
  // CLear buffer
  int len = BLE_BUFFER_SIZE;
  uint8_t *p = (void*) BLE_Rx_buffer;
  while(len > 0)
  {
    *p = 0;
    p++;
    len--;
  }
  __BLE_UART_DMA_STOP(); //just in case
  __BLE_UART_DMA_START_RXBUFFER();
}

void clear()
{
  Write_BELL(OFF);
  Write_LED_RESET(ON);

  // turn off LEDs for each module
  //Write_LED_AR(OFF);
  //Write_LED_BR(OFF);
  //Write_LED_CR(OFF);
  //Write_LED_DR(OFF);

  for (int i =1;i<=20;i++)
  {
    Write_LED(i, OFF);
  }

  // trap it here until button released
  while(Read_btn_Reset()==LOW)
  {
#ifndef UART_DISABLE
    BLE_CLearStart();
#endif
    myDelay(200);
  }

  Write_LED_RESET(OFF);

#ifndef UART_DISABLE
  BLE_SendBtnNo(0);
  BLE_CLearEnd();
#endif

  // clear demo
  Write_LED_DEMO(OFF);
  demo_no = 0; //break out of demos
#ifndef UART_DISABLE
  BLE_demo();
#endif
}

// to protect from bouncing
//uint16_t last_demo_btn_tm;
//
//void myCode_ExtIntCallback(uint16_t INT_Pin)
//{
//  if (INT_Pin == BTN_RESET_INT_Pin) //GPIO_EXTI11 same as BTN_RESET_INT_Pin
//  {
//    bBuzzerDisable = TRUE;
//    demo_no = 0;
//    //clear(); // call clear() in software instead
//  }
//
//  if (INT_Pin == BTN_DEMO_INT_Pin) //GPIO_EXTI10 same as BTN_DEMO_INT_Pin
//  {
//    if (TICKER - last_demo_btn_tm > 100) //100ms delay anti bouncing
//    {
//    last_demo_btn_tm = TICKER;
//
//    demo_no++;
//    if (demo_no > 3) demo_no = 0;
//    }
//  }
//}


void BLE_lastPlayer()
{
  UCHAR text[BLE_MSG_LEN];
  text[0] = 'V';
  text[1] = '0';
  text[2] = '0';
  text[3] = BM_SEPARATOR;
  text[4] = 0;

  uint8_to_HexChar2(&text[1], last_player);
  BLE_nByteSend(text, 4);
}


void BLE_demo()
{
  UCHAR text[BLE_MSG_LEN];
  text[0] = 'M';
  text[1] = '0';
  text[2] = '0' + demo_no;
  text[3] = BM_SEPARATOR;
  text[4] = 0;

  BLE_nByteSend(text, 4);
}


void BLE_CLearStart()
{
  UCHAR text[BLE_MSG_LEN];
  text[0] = '+';
  text[1] = 'C';
  text[2] = 'L';
  text[3] = BM_SEPARATOR;
  text[4] = 0;

  BLE_nByteSend(text, 4);
}

void BLE_CLearEnd()
{
  UCHAR text[BLE_MSG_LEN];
  text[0] = '-';
  text[1] = 'C';
  text[2] = 'L';
  text[3] = BM_SEPARATOR;
  text[4] = 0;

  BLE_nByteSend(text, 4);
}


// Reset: +RS, +CL
// Last player pressed: V00 --> V18 = player #18 press last time before reset
// Enter demo:  M00, M01, M02, M03
// Set Light delay: L25 = 25s

void BLE_ReceiveHalfBufferCallback()
{
__NOP();
}

// Callback function when received full buffer
// Used in main.c --> HAL_UART_RxCpltCallback(UART_HandleTypeDef *huart)
// Only receive 3 byte each time
void BLE_ReceiveFullBufferCallback()
{
#ifndef UART_DISABLE

  uint8_t tnum;
  UCHAR text[BLE_MSG_LEN];
  switch (BLE_Rx_buffer[0])
  {
  case '+': // C for Clear
  case '-':
    if (BLE_Rx_buffer[1] == 'C' || BLE_Rx_buffer[1] == 'R')
    {
      Write_LED_RESET(ON);
      bResetDown = TRUE;
      myDelay(200); //let the reset LED on for 200ms as visual feedback
      text[0] = '-';
      text[1] = 'C';
      text[2] = 'L';
      text[3] = BM_SEPARATOR;
      text[4] = 0;
      clear();
      BLE_nByteSend(text, 4); // acknowledge the reset
    }
    break;

  case 'M': // M00, M01, M02, M03
    tnum = BLE_Rx_buffer[2]-48; //48..57 = '0'..'9'
    if (tnum <1 || tnum>3) tnum = 0;
    demo_no = tnum; // show demo light

    BLE_demo();
    break;

  case 'V': // request last player pressed
    text[0] = 'V';
    text[1] = '0';
    text[2] = '0';
    text[3] = BM_SEPARATOR;
    text[4] = 0;

    uint8_to_HexChar2(&text[1], last_player);
    BLE_nByteSend(text, 4);
    break;

  case 'L': // L01.. L20
    HexChar2_to_uint8(&tnum, &BLE_Rx_buffer[1]);

    if (tnum == 0)  //if 0, just reply with current setting
    {
      BLE_SendDelaySetting();
      break;
    }

    // limit to 1..60 second, default 10s
    if (tnum<1 || tnum>60) tnum = 10; //sanity check

    if (tnum != led_delay) //only write down if new setting is different
    {
      led_delay = tnum;
      Flash_Write();
    }

    // reply with current setting
    BLE_SendDelaySetting();
    break;
  }
  _BLE_StartDMA_Receiving();  // clear buffer, start listening again

#endif
}


UCHAR t_btn[BLE_MSG_LEN] = {'P', '0', '0', BM_SEPARATOR, 0}; // P for players button number
UCHAR t_ping[BLE_MSG_LEN] = {'L', '0', '0', BM_SEPARATOR, 0}; // L for led delay time in second

// send a ping every 3 seconds with data of delay times
void BLE_SendDelaySetting()
{
  t_ping[0] = 'L';
  t_ping[1] = '0';
  t_ping[2] = '0';
  t_ping[3] = BM_SEPARATOR;
  t_ping[4] = 0;

  uint8_to_HexChar2(&t_ping[1], led_delay);
  BLE_nByteSend(t_ping, 4);
}

// send button number when a player presses
void BLE_SendBtnNo(uint8_t btn_no)
{
  if (btn_no >20) return; // over 20, do nothing

  t_btn[0] = 'P';
  t_btn[1] = '0';
  t_btn[2] = '0';
  t_btn[3] = BM_SEPARATOR;
  t_btn[4] = 0;

  // btn_no == 0 --> no button pressed, to reset status on the app
  uint8_to_HexChar2(&t_btn[1], btn_no);
  BLE_nByteSend(t_btn, 4);
}

void myInit()
{
  // init UART
  HAL_UART_Init(_HBLE);

  // init DMA for UART
  HAL_DMA_Init(_HBLE_DMA_TX);
  HAL_DMA_Init(_HBLE_DMA_RX);

  // link DMA to UART TX and RX
  __BLE_LINKDMA_TX();
  __BLE_LINKDMA_RX();

  _BLE_StartDMA_Receiving(); // clear buffer then start another listening

  HAL_TIM_Base_Start(&htim17);
  HAL_TIM_Base_Start(&htim16);
  HAL_TIM_Base_Start(&htim15);
  HAL_TIM_Base_Start(&htim14);

  // load default delay timings
  load_settings();

  Write_LED_AR(ON);
  Write_LED_BR(ON);
  Write_LED_CR(ON);
  Write_LED_DR(ON);

}


BOOL myDelay(uint16_t time_ms)
{
  DELAY_CNT = 0;
  while (DELAY_CNT < time_ms && bResetDown == FALSE)
  {
    if (Read_btn_Reset() == LOW || bResetDown == TRUE)
    {
      bResetDown = TRUE;
      return FAIL;
    }
    __NOP();
  }
  return SUCCESS;
}


void doButton(uint8_t btn_no)
{
  BOOL stat;
  last_player = btn_no;
  if (Read_btn_Reset() == LOW) return;
  Write_BELL(ON);
  Write_LED(btn_no, ON);

#ifndef UART_DISABLE
  //dump data to BLE
  BLE_SendBtnNo(btn_no);
#endif

  stat = myDelay(100); // delay for RL bell to activate module JQ6500

  Write_BELL(OFF); // only play sound after seeing a pulse

  if (stat == FAIL) //if interrupted by reset button
  {
    clear();
    return;
  }

  //send BLE data again to make sure
  //BLE_SendBtnNo(btn_no);

  stat = myDelay(led_delay * 1000); // extra delay LED before reset
  // if (stat == FAIL) ------ // if delay ends sooner, no need to interpret it
  clear();
#ifndef UART_DISABLE
  BLE_SendBtnNo(0);
#endif
}


//uint16_t tcount, lcount; // use for counting time in demos

void mainLoop()
{
  if (Read_btn_Reset() == LOW)
  {
#ifndef UART_DISABLE
    BLE_CLearStart();
#endif
    while (Read_btn_Reset() == LOW) // Trap here while reset button is held down
    {
      Write_LED_RESET(ON);

    }
#ifndef UART_DISABLE
    BLE_CLearEnd();
#endif
  }

  // clear LEDs state
  Write_LED_RESET(OFF);
  Write_LED_DEMO(OFF);

  // clear demo state
  demo_no=0;

  // clear bResetDown flag
  bResetDown = FALSE;

  // check for demo button
  if (Read_btn_Demo() == LOW){myDelay(150);demo_no=1;}

  // scanning buttons, faster code compare to for loop or while loop
  if (Read_btn_A1() == LOW) {doButton(1);return;}
  if (Read_btn_A2() == LOW) {doButton(2);return;}
  if (Read_btn_A3() == LOW) {doButton(3);return;}
  if (Read_btn_A4() == LOW) {doButton(4);return;}
  if (Read_btn_A5() == LOW) {doButton(5);return;}

  if (Read_btn_B1() == LOW) {doButton(6);return;}
  if (Read_btn_B2() == LOW) {doButton(7);return;}
  if (Read_btn_B3() == LOW) {doButton(8);return;}
  if (Read_btn_B4() == LOW) {doButton(9);return;}
  if (Read_btn_B5() == LOW) {doButton(10);return;}

  if (Read_btn_C1() == LOW) {doButton(11);return;}
  if (Read_btn_C2() == LOW) {doButton(12);return;}
  if (Read_btn_C3() == LOW) {doButton(13);return;}
  if (Read_btn_C4() == LOW) {doButton(14);return;}
  if (Read_btn_C5() == LOW) {doButton(15);return;}

  if (Read_btn_D1() == LOW) {doButton(16);return;}
  if (Read_btn_D2() == LOW) {doButton(17);return;}
  if (Read_btn_D3() == LOW) {doButton(18);return;}
  if (Read_btn_D4() == LOW) {doButton(19);return;}
  if (Read_btn_D5() == LOW) {doButton(20);return;}

#ifndef UART_DISABLE
  if (PING_CNT > 3000) //send ping every 3s
  {
    PING_CNT = 0;
    BLE_SendDelaySetting();
    BLE_lastPlayer();
    BLE_demo();
    _BLE_StartDMA_Receiving(); // start fresh in case it was ended
  }
#endif

  // Just a note
  // one board have the pin for demo button short circuit to ground, so that why this test of demo button

#ifdef DEMO_ENABLE
  // doing demo, break out of demo with reset button
  while (demo_no > 0)
  {
    if (Read_btn_Reset() == LOW) return;

    while(demo_no ==1) //demo1: just turn light on when pressed, no lock out
    {
      if (Read_btn_Reset() == LOW) return;
      if (Read_btn_Demo() == LOW){myDelay(150);demo_no=2;}
      for (int i = 1;i<=20;i++)
      {
        if (Read_btn_Reset() == LOW) return;
        if (Read_btn_Demo() == LOW){myDelay(150);demo_no=2;}
        if (Read_Btn(i) == LOW) Write_LED(i, ON);
        else Write_LED(i, OFF);
      }

      // Blinking LED, once every 1s
      if (DEMO_CNT > 400)
      {
        DEMO_CNT = 0;
        Write_LED_DEMO(ON);
#ifndef UART_DISABLE
        BLE_demo();
#endif
      }
      if (DEMO_CNT > 200)
      {
        Write_LED_DEMO(OFF);
      }
    }

    while(demo_no ==2) // LED chasing
    {
#ifndef UART_DISABLE
      BLE_demo();
#endif
      BOOL stat;
      if (Read_btn_Reset() == LOW) return;
      if (Read_btn_Demo() == LOW){myDelay(150);demo_no=3;}
      Write_LED_DEMO(ON);
      for (int i = 1;i<=20;i++)
      {
        if (Read_btn_Reset() == LOW) return;
        if (Read_btn_Demo() == LOW){myDelay(150);demo_no=3;}
        Write_LED(i, ON);
        stat = myDelay(30);
        if (Read_btn_Demo() == LOW){myDelay(150);demo_no=3;}
        Write_LED(i, OFF);
        if (stat == FAIL) return;
      }
      Write_LED_DEMO(OFF);
      stat = myDelay(200);
      if (stat == FAIL) return;
    }

    while(demo_no ==3) // all on - off
    {
#ifndef UART_DISABLE
      BLE_demo();
#endif
      if (Read_btn_Reset() == LOW) return;
      if (Read_btn_Demo() == LOW){myDelay(150);demo_no=1;}
      Write_LED_DEMO(ON);
      for (int i = 1;i<=20;i++) Write_LED(i, ON);

      if (Read_btn_Demo() == LOW){myDelay(150);demo_no=1;}
      BOOL stat = myDelay(200);
      if (Read_btn_Demo() == LOW){myDelay(150);demo_no=1;}
      for (int i = 1;i<=20;i++) Write_LED(i, OFF);
      if (Read_btn_Demo() == LOW){myDelay(150);demo_no=1;}
      if (stat == SUCCESS) myDelay(200);
      Write_LED_DEMO(OFF);
      if (Read_btn_Demo() == LOW){myDelay(150);demo_no=1;}
      if (stat == FAIL) return;
    }
  }
#endif
}

void myMain()
{
  // init stuffs
  myInit();


  while(1)
  {
    mainLoop();
  }

}



#endif /* MYCODE_H_ */
