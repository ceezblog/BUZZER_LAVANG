/* USER CODE BEGIN Header */
/**
  ******************************************************************************
  * @file           : main.h
  * @brief          : Header for main.c file.
  *                   This file contains the common defines of the application.
  ******************************************************************************
  * @attention
  *
  * Copyright (c) 2026 STMicroelectronics.
  * All rights reserved.
  *
  * This software is licensed under terms that can be found in the LICENSE file
  * in the root directory of this software component.
  * If no LICENSE file comes with this software, it is provided AS-IS.
  *
  ******************************************************************************
  */
/* USER CODE END Header */

/* Define to prevent recursive inclusion -------------------------------------*/
#ifndef __MAIN_H
#define __MAIN_H

#ifdef __cplusplus
extern "C" {
#endif

/* Includes ------------------------------------------------------------------*/
#include "stm32g0xx_hal.h"

/* Private includes ----------------------------------------------------------*/
/* USER CODE BEGIN Includes */

/* USER CODE END Includes */

/* Exported types ------------------------------------------------------------*/
/* USER CODE BEGIN ET */

/* USER CODE END ET */

/* Exported constants --------------------------------------------------------*/
/* USER CODE BEGIN EC */

/* USER CODE END EC */

/* Exported macro ------------------------------------------------------------*/
/* USER CODE BEGIN EM */

/* USER CODE END EM */

/* Exported functions prototypes ---------------------------------------------*/
void Error_Handler(void);

/* USER CODE BEGIN EFP */

/* USER CODE END EFP */

/* Private defines -----------------------------------------------------------*/
#define A_LED5_Pin GPIO_PIN_11
#define A_LED5_GPIO_Port GPIOC
#define B_LEDR_Pin GPIO_PIN_12
#define B_LEDR_GPIO_Port GPIOC
#define A_LEDR_Pin GPIO_PIN_13
#define A_LEDR_GPIO_Port GPIOC
#define KEY_BTN_ONBOARD_Pin GPIO_PIN_0
#define KEY_BTN_ONBOARD_GPIO_Port GPIOC
#define C_LEDR_Pin GPIO_PIN_1
#define C_LEDR_GPIO_Port GPIOC
#define D_LEDR_Pin GPIO_PIN_2
#define D_LEDR_GPIO_Port GPIOC
#define C_LED5_Pin GPIO_PIN_3
#define C_LED5_GPIO_Port GPIOC
#define D_LED5_Pin GPIO_PIN_0
#define D_LED5_GPIO_Port GPIOA
#define C_LED4_Pin GPIO_PIN_1
#define C_LED4_GPIO_Port GPIOA
#define D_LED4_Pin GPIO_PIN_2
#define D_LED4_GPIO_Port GPIOA
#define C_LED3_Pin GPIO_PIN_3
#define C_LED3_GPIO_Port GPIOA
#define D_LED3_Pin GPIO_PIN_4
#define D_LED3_GPIO_Port GPIOA
#define C_LED2_Pin GPIO_PIN_5
#define C_LED2_GPIO_Port GPIOA
#define D_LED2_Pin GPIO_PIN_6
#define D_LED2_GPIO_Port GPIOA
#define C_LED1_Pin GPIO_PIN_7
#define C_LED1_GPIO_Port GPIOA
#define D_LED1_Pin GPIO_PIN_4
#define D_LED1_GPIO_Port GPIOC
#define C_BTN5_Pin GPIO_PIN_5
#define C_BTN5_GPIO_Port GPIOC
#define D_BTN5_Pin GPIO_PIN_0
#define D_BTN5_GPIO_Port GPIOB
#define C_BTN4_Pin GPIO_PIN_1
#define C_BTN4_GPIO_Port GPIOB
#define D_BTN4_Pin GPIO_PIN_2
#define D_BTN4_GPIO_Port GPIOB
#define C_BTN3_Pin GPIO_PIN_10
#define C_BTN3_GPIO_Port GPIOB
#define D_BTN3_Pin GPIO_PIN_11
#define D_BTN3_GPIO_Port GPIOB
#define C_BTN2_Pin GPIO_PIN_12
#define C_BTN2_GPIO_Port GPIOB
#define D_BTN2_Pin GPIO_PIN_13
#define D_BTN2_GPIO_Port GPIOB
#define C_BTN1_Pin GPIO_PIN_14
#define C_BTN1_GPIO_Port GPIOB
#define D_BTN1_Pin GPIO_PIN_15
#define D_BTN1_GPIO_Port GPIOB
#define BTN_RESET_Pin GPIO_PIN_8
#define BTN_RESET_GPIO_Port GPIOA
#define BTN_DEMO_Pin GPIO_PIN_9
#define BTN_DEMO_GPIO_Port GPIOA
#define LED_RESET_Pin GPIO_PIN_6
#define LED_RESET_GPIO_Port GPIOC
#define LED_DEMO_Pin GPIO_PIN_7
#define LED_DEMO_GPIO_Port GPIOC
#define RL_BELL_Pin GPIO_PIN_11
#define RL_BELL_GPIO_Port GPIOA
#define B_BTN1_Pin GPIO_PIN_12
#define B_BTN1_GPIO_Port GPIOA
#define A_BTN1_Pin GPIO_PIN_15
#define A_BTN1_GPIO_Port GPIOA
#define B_BTN2_Pin GPIO_PIN_8
#define B_BTN2_GPIO_Port GPIOC
#define A_BTN2_Pin GPIO_PIN_9
#define A_BTN2_GPIO_Port GPIOC
#define B_BTN3_Pin GPIO_PIN_0
#define B_BTN3_GPIO_Port GPIOD
#define A_BTN3_Pin GPIO_PIN_1
#define A_BTN3_GPIO_Port GPIOD
#define B_BTN4_Pin GPIO_PIN_2
#define B_BTN4_GPIO_Port GPIOD
#define A_BTN4_Pin GPIO_PIN_3
#define A_BTN4_GPIO_Port GPIOD
#define B_BTN5_Pin GPIO_PIN_4
#define B_BTN5_GPIO_Port GPIOD
#define A_BTN5_Pin GPIO_PIN_5
#define A_BTN5_GPIO_Port GPIOD
#define B_LED1_Pin GPIO_PIN_6
#define B_LED1_GPIO_Port GPIOD
#define A_LED1_Pin GPIO_PIN_3
#define A_LED1_GPIO_Port GPIOB
#define B_LED2_Pin GPIO_PIN_4
#define B_LED2_GPIO_Port GPIOB
#define A_LED2_Pin GPIO_PIN_5
#define A_LED2_GPIO_Port GPIOB
#define B_LED3_Pin GPIO_PIN_6
#define B_LED3_GPIO_Port GPIOB
#define A_LED3_Pin GPIO_PIN_7
#define A_LED3_GPIO_Port GPIOB
#define B_LED4_Pin GPIO_PIN_8
#define B_LED4_GPIO_Port GPIOB
#define A_LED4_Pin GPIO_PIN_9
#define A_LED4_GPIO_Port GPIOB
#define B_LED5_Pin GPIO_PIN_10
#define B_LED5_GPIO_Port GPIOC

/* USER CODE BEGIN Private defines */

/* USER CODE END Private defines */

#ifdef __cplusplus
}
#endif

#endif /* __MAIN_H */
