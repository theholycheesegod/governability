using CTRE.Phoenix;
using CTRE.Phoenix.Controller;
using CTRE.Phoenix.MotorControl;
using CTRE.Phoenix.MotorControl.CAN;
using Microsoft.SPOT;
using System;
using System.Text;
using System.Threading;

namespace mail
{
    public class Program
    {
        /* create a talon */
        static TalonSRX rightSlave = new TalonSRX(4);
        static TalonSRX right = new TalonSRX(3);
        static TalonSRX leftSlave = new TalonSRX(1);
        static TalonSRX left = new TalonSRX(2);
        static bool disable = false;

        static StringBuilder stringBuilder = new StringBuilder();

        static CTRE.Phoenix.Controller.Xbox360Gamepad _gamepad = null;

        public static void Main()
        {


            /* loop forever */
            while (true)
            {
                if (null == _gamepad)
                    _gamepad = new Xbox360Gamepad(UsbHostDevice.GetInstance(), 0);
                bool spinButton1 = _gamepad.GetButton(1);
                bool spinButton2 = _gamepad.GetButton(2);
                bool spinButton3 = _gamepad.GetButton(3);
                bool spinButton4 = _gamepad.GetButton(4);
                if (spinButton1 && spinButton2 && spinButton3 && spinButton4)
                {
                    disable = true;
                }
                if (disable == false)
                {
                    /* drive robot using gamepad */
                    Drive();
                    /* print whatever is in our string builder */
                    Debug.Print(stringBuilder.ToString());
                    stringBuilder.Clear();
                    Debug.Print("Enabled");
                    /* feed watchdog to keep Talon's enabled */
                    CTRE.Phoenix.Watchdog.Feed();
                    /* run this task every 20ms */
                    Thread.Sleep(40);

                }
                else
                {
                    Debug.Print("Disabled");
                }
                  
                }
        }
        /**
         * If value is within 10% of center, clear it.
         * @param value [out] floating point value to deadband.
         */

        static void Deadband(ref float value)
        {
            if (value < -0.10)
            {
                /* outside of deadband */
            }
            else if (value > +0.10)
            {
                /* outside of deadband */
            }
            else
            {
                /* within 10% so zero it */
                value = 0;
            }
        }
        static void Drive()
        {
            if (null == _gamepad)
                _gamepad = new Xbox360Gamepad(UsbHostDevice.GetInstance(), 0);

            float x = _gamepad.GetAxis(0);
            float y = _gamepad.GetAxis(1);
            float twist = _gamepad.GetAxis(2);
            float rightTrigger = _gamepad.GetAxis(5);

            double speedMultiply = 1;


           
            bool spinButton5 = _gamepad.GetButton(9);
            bool speedBoost = _gamepad.GetButton(8);
            bool speedBoost1 = _gamepad.GetButton(7);


            Deadband(ref x);
            Deadband(ref y);
            Deadband(ref twist);


            float leftThrot = y + twist;
            float rightThrot = y - twist;


  

         
                
                    // JOYSTICK DRIVE MODE
                    left.Set(ControlMode.PercentOutput, leftThrot * speedMultiply);
                    leftSlave.Set(ControlMode.PercentOutput, leftThrot * speedMultiply);
                    right.Set(ControlMode.PercentOutput, -rightThrot * speedMultiply);
                    rightSlave.Set(ControlMode.PercentOutput, -rightThrot * speedMultiply);
                
            
       
            stringBuilder.Append("\t");
            stringBuilder.Append(x);
            stringBuilder.Append("\t");
            stringBuilder.Append(y);
            stringBuilder.Append("\t");
            stringBuilder.Append(twist);
        }
    }
}


    //fromage, Chedder: nouns
