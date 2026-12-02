using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(SpriteRenderer), typeof(CircleCollider2D))]
public class StarGoal : MonoBehaviour
{
    public IntroCutscene cutscene;
    public string nextScene = "";
    [TextArea]
    public string[] endLines = {
        "Başardın.",
        "Ama yol daha bitmedi."
    };// boşsa aynı level baştan yüklenir
    public Color color = new Color(1f, 0.85f, 0.2f);
    public float bobHeight = 0.15f;
    public float spinSpeed = 30f;

    bool used;
    Vector3 startPos;

    void Awake()
    {
        GetComponent<CircleCollider2D>().isTrigger = true;
        GetComponent<SpriteRenderer>().sprite = MakeStar(128, 5, 0.42f);
        GetComponent<SpriteRenderer>().color = color;
        startPos = transform.position;
    }

    void Update()
    {
        transform.position = startPos + Vector3.up * Mathf.Sin(Time.time * 2f) * bobHeight;
        transform.Rotate(0f, 0f, spinSpeed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (used || other.GetComponent<PlayerMovement>() == null) return;
        used = true;

        cutscene.Play(() =>
        {
            if (string.IsNullOrEmpty(nextScene))
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            else
                SceneManager.LoadScene(nextScene);
        }, true, endLines);
    }

    // koddan çokgen yıldız çiz
    static Sprite MakeStar(int size, int points, float innerRatio)
    {
        Vector2[] poly = new Vector2[points * 2];
        for (int i = 0; i < poly.Length; i++)
        {
            float ang = Mathf.PI / 2f + i * Mathf.PI / points;
            float rad = (i % 2 == 0) ? 1f : innerRatio;
            poly[i] = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * rad;
        }

        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                Vector2 p = new Vector2((x + 0.5f) / size * 2f - 1f, (y + 0.5f) / size * 2f - 1f);
                tex.SetPixel(x, y, Inside(poly, p) ? Color.white : Color.clear);
            }
        tex.Apply();

        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    static bool Inside(Vector2[] poly, Vector2 p)
    {
        bool inside = false;
        for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++)
        {
            if ((poly[i].y > p.y) != (poly[j].y > p.y) &&
                p.x < (poly[j].x - poly[i].x) * (p.y - poly[i].y) / (poly[j].y - poly[i].y) + poly[i].x)
                inside = !inside;
        }
        return inside;
    }
}