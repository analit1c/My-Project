using UnityEngine;

public class ArenaGame : MonoBehaviour
{
    private GameSettings settings;
    private PlayerController player;
    private Sprite shape;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void StartArena()
    {
        new GameObject("Arena Game").AddComponent<ArenaGame>();
    }

    private void Start()
    {
        settings = new GameSettings(100, 25);
        var texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();
        shape = Sprite.Create(texture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
        Camera.main.orthographic = true;
        Camera.main.backgroundColor = new Color(0.12f, 0.14f, 0.2f);
        Camera.main.orthographicSize = 5.5f;
        Camera.main.transform.position = new Vector3(0, 0, -10);

        player = CreateCircle("Player", Vector2.zero, new Color(0.25f, 0.55f, 1f), 0.35f)
            .AddComponent<PlayerController>();
        var body = player.gameObject.AddComponent<Rigidbody2D>();
        body.gravityScale = 0;
        body.constraints = RigidbodyConstraints2D.FreezeRotation;
        player.gameObject.AddComponent<CircleCollider2D>();

        CreatePickup(-3, -2);
        CreatePickup(3, 2);
        CreatePickup(-3, 2);
        CreateTrap(-2, 0);
        CreateTrap(2, -1);
        CreateTrap(0, 3);
        CreateWall(0, -4.5f, 8, 0.25f);
        CreateWall(0, 4.5f, 8, 0.25f);
        CreateWall(-4, 0, 0.25f, 9);
        CreateWall(4, 0, 0.25f, 9);
    }

    private void CreatePickup(float x, float y)
    {
        var pickup = CreateCircle("Energy", new Vector2(x, y), new Color(0.25f, 0.9f, 0.4f), 0.25f);
        pickup.AddComponent<CircleCollider2D>().isTrigger = true;
        pickup.AddComponent<EnergyPickup>().SetAmount(settings.PickupAmount);
    }

    private void CreateTrap(float x, float y)
    {
        var trap = CreateCircle("Trap", new Vector2(x, y), new Color(0.95f, 0.25f, 0.25f), 0.35f);
        trap.AddComponent<CircleCollider2D>().isTrigger = true;
        trap.AddComponent<SpikeTrap>();
    }

    private GameObject CreateCircle(string objectName, Vector2 position, Color color, float size)
    {
        var item = new GameObject(objectName);
        item.transform.position = position;
        item.transform.localScale = Vector3.one * size * 2;
        var renderer = item.AddComponent<SpriteRenderer>();
        renderer.sprite = shape;
        renderer.color = color;
        return item;
    }

    private void CreateWall(float x, float y, float width, float height)
    {
        var wall = new GameObject("Wall");
        wall.transform.position = new Vector2(x, y);
        wall.transform.localScale = new Vector3(width, height, 1);
        wall.AddComponent<BoxCollider2D>();
        var renderer = wall.AddComponent<SpriteRenderer>();
        renderer.sprite = shape;
        renderer.color = new Color(0.2f, 0.22f, 0.28f);
    }

    private void OnGUI()
    {
        GUI.Label(new Rect(16, 12, 350, 30), $"Energy: {player.Energy} / 100");
        GUI.Label(new Rect(16, 36, 500, 30), "Move: WASD or arrow keys | Green: energy | Red: trap");
        if (!player.IsAlive)
            GUI.Label(new Rect(Screen.width / 2 - 55, Screen.height / 2, 200, 40), "Out of energy!");
    }
}
