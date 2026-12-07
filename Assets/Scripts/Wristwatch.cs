using System.Collections;
using TMPro;
using UnityEngine;

public class Wristwatch : MonoBehaviour
{
    public TMP_Text timer;
    
    public const int how_much_is_an_hour = 45;
    public const int totalSeconds = 315;
    public const int startHour24 = 22;   // 10 PM
    public const int maxIndex = 8; // 6 AM

    private int what_was_the_last_hour = -1;
    private bool change = false;
    
    public void UpdateTimer(int secondsleft)
    {


        int elapsed = Mathf.Clamp(totalSeconds - secondsleft, 0, totalSeconds);
        int index = Mathf.Clamp(elapsed / how_much_is_an_hour, 0, maxIndex);

        int hour24 = (startHour24 + index) % 24; // big fan of military
        int hour12 = hour24 % 12 == 0 ? 12 : hour24 % 12;
        
        if (hour12 != what_was_the_last_hour)
        {
            what_was_the_last_hour = hour12;
            change = true;
        }
        

        if (10 <= hour12 && hour12 < 12)
        {
            timer.text = hour12.ToString() + ":00" + " PM" ;
        }
        else
        {
            timer.text = "0" + hour12.ToString() + ":00" + " AM";
        }

        if (change == true)
        {
            StartCoroutine(Blink());
            change = false;
        }
        
    }

    IEnumerator Blink()
    {
        for (int j = 0; j < 3; j++)
        {
            // fade out
            for (int i = 0; i < 100; i++)
            {
                Color c = timer.color;
                c.a -= 0.01f;
                timer.color = c;
                yield return null;
            }

            // fade back in
            for (int i = 0; i < 100; i++)
            {
                Color c = timer.color;
                c.a += 0.01f;
                timer.color = c;
                yield return null;
            }
        }
    }
}
