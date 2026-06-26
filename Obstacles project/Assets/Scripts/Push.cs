using UnityEngine;
using UnityEngine.UIElements;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public Vector3 closedScale = new Vector3(1, 1, 1);
    public Vector3 openScale = new Vector3(1, 5, 1); // الارتفاع اللي هيخبط فيه
    public float slamSpeed = 20f; // سرعة الخبطة (خليها عالية)
    public float retractSpeed = 2f; // سرعة الرجوع (خليها بطيئة)
    public float waitTime = 2f; // الوقت اللي بيستناه وهو مقفول

    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= waitTime)
        {
            // الخبطة الفجائية
            transform.localScale = Vector3.Lerp(transform.localScale, openScale, Time.deltaTime * slamSpeed);

            // لو وصل تقريباً للحجم الأقصى، يبدأ يرجع
            if (Vector3.Distance(transform.localScale, openScale) < 0.1f)
            {
                timer = 0; // صفر التايمر عشان يرجع يلم نفسه
            }
        }
        else
        {
            // الرجوع ببطء لمكانه
            transform.localScale = Vector3.Lerp(transform.localScale, closedScale, Time.deltaTime * retractSpeed);
        }
    }
}
