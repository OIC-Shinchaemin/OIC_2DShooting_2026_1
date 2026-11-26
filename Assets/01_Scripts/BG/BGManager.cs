using UnityEditor.Experimental.GraphView;
using UnityEngine;

// <summary>
// BGManagerƒNƒ‰ƒX‚ÍA”wŒi‚ÌŠÇ—‚ðs‚¤‚½‚ß‚ÌƒXƒNƒŠƒvƒg‚Å‚·B
public class BGManager : MonoBehaviour
{
    // ”wŒi‚ÌGameObject‚ðŠi”[‚·‚é”z—ñ
    [SerializeField] private GameObject[] backgrounds;
        
    void Start()
    {
        if (backgrounds.Length > 0) {
            foreach (var background in backgrounds)
            {
                InstantiateBG(background);
            }
        }
    }

    private void InstantiateBG(GameObject background)
    {
        SpriteRenderer sr = background.GetComponent<SpriteRenderer>();
        float height = sr.bounds.size.y;
        for (int i = 0; i < 2; i++)
        {
            Instantiate(background, new Vector3(0, i * height, 0)
                        , Quaternion.identity, transform);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
