using UnityEngine;

public class PlayerShooter : MonoBehaviour // 조준 및 발사 실행만, 발사 가능 state를 playerGun에서 정보 받아오기
{
    [SerializeField] private MouseTracker mouseTracker;
    private Vector3 mousePos;
    private Vector2 aimDirection;
    private SpriteRenderer gunSprite; // 추후 playerGun에서 정보 가져오기

    private void Update()
    {
        mousePos = Camera.main.ScreenToWorldPoint(mouseTracker.MousePos);
        mousePos.z = 0f;

        aimDirection = (mousePos - transform.position).normalized;
    }

}
