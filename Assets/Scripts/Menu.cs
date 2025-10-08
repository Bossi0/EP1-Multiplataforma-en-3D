using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;


public class Menu : MonoBehaviour
{
    private Transform _objectTransform = null;
    private PrimitiveType _form = default;
    private Color _color;

    [Header("Menu")]

    [SerializeField] private Button PlayButton = null;
    [SerializeField] private Button BackButton = null;
    [SerializeField] private Move Panel = null;

    [Header("Forms")]

    [SerializeField] private Button CubeButton = null;
    [SerializeField] private Button SphereButton = null;
    [SerializeField] private Button CylinderButton = null;
    [SerializeField] private Button CapsuleButton = null;

    [Header("Colors")]

    [SerializeField] private Button RedButton = null;
    [SerializeField] private Button BlueButton = null;
    [SerializeField] private Button YellowButton = null;
    [SerializeField] private Button GreenButton = null;

    private void Awake()
    {
        PlayButton.onClick.AddListener(() =>
        {
            print($"Form: {_form} - Color {_color}");
            Panel.MoveX(-1920);
            _objectTransform = GameObject.CreatePrimitive(_form).transform;
            _objectTransform.position = Vector3.up * 10;
            _objectTransform.GetComponent<Renderer>().material.color = _color;
            _objectTransform.AddComponent<Movement>().MoveTo(Vector3.zero);
        });

        BackButton.onClick.AddListener(() =>
        {
            print("Back");
            _objectTransform.AddComponent<Movement>().MoveTo(Vector3.down * 8);


            Panel.MoveX(0);

        });

        CubeButton.onClick.AddListener(() => { _form = PrimitiveType.Cube; });
        SphereButton.onClick.AddListener(() => { _form = PrimitiveType.Sphere; });
        CylinderButton.onClick.AddListener(() => { _form = PrimitiveType.Cylinder; });
        CapsuleButton.onClick.AddListener(() => { _form = PrimitiveType.Capsule; });

        RedButton.onClick.AddListener(() => { _color = Color.red; });
        BlueButton.onClick.AddListener(() => { _color = Color.blue; });
        YellowButton.onClick.AddListener(() => { _color = Color.yellow; });
        GreenButton.onClick.AddListener(() => { _color = Color.green; });

    }

    private void Update()
    {
        if (_objectTransform)
        {
            _objectTransform.Rotate(50 * Time.deltaTime, 50 * Time.deltaTime, 50 * Time.deltaTime);
        }

    }
}
