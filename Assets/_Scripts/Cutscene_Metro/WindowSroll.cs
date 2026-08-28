using UnityEngine;

public class WindowSroll : MonoBehaviour
{

    [SerializeField] private float speed = 0.5f;
    Renderer rend;

    void Start()
    {
        rend = GetComponent<Renderer>();
    }

    void Update()
    {
        rend.material.mainTextureOffset += new Vector2(speed * Time.deltaTime, 0);
    }
}
