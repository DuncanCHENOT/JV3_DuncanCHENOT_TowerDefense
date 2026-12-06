using UnityEngine;

public class TurretSupport : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Color hoverColor = Color.yellow;
    [SerializeField] private Color occupiedColor = Color.red;

    private GameObject turret;
    private Renderer rend;
    private Color baseColor;

    private void Start()
    {
        rend = GetComponent<Renderer>();
        baseColor = rend.material.color;
    }

    public bool HasTurret()
    {
        return turret != null;
    }

    public void Hover()
    {
        if (turret == null)
        {
            rend.material.color = hoverColor;
        }
        else
        {
            rend.material.color = occupiedColor;
        }
    }

    public void StopHover()
    {
        rend.material.color = baseColor;
    }
    
    public void BuildTurret(TurretData data)
    {
        Vector3 position = transform.position + Vector3.up * (transform.localScale.y / 2f);
        turret = Instantiate(data.GetPrefab(), position, Quaternion.identity);
        
        turret.GetComponent<Turret>().Init(data);
    }

    public void SellTurret()
    {
        gameManager.AddMoney(Mathf.CeilToInt(turret.GetComponent<Turret>().GetCost() * 0.7f));
        Destroy(turret);
        turret = null;
    }
}
