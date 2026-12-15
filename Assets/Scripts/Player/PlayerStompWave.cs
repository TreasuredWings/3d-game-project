using UnityEngine;

public class PlayerStompWave : MonoBehaviour
{
    public float MaxSize = 15f;
    public float GrowthSpeed = 60f;

    // Update is called once per frame
    void Update()
    {
        if (transform.localScale.x < MaxSize && transform.localScale.y < MaxSize)
        {
            float growth = GrowthSpeed * Time.deltaTime;
            transform.localScale += new Vector3(growth, 0, growth);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
