using UnityEngine;

/// <summary>
/// 動く床の子オブジェクトにアタッチし、乗ってきたオブジェクトの親子関係を制御する。
/// スケール不均等による変形バグを防ぐため、親のRootオブジェクトを乗客の親として設定する。
/// 側面に触れただけでは運ばないよう、上から乗ったときだけ親子関係を設定する。
/// </summary>
public class PlatformPassengerHandler : MonoBehaviour
{
    [SerializeField] private float passengerNormalThreshold = -0.7f; // 床側で受け取る法線は「プレイヤー→床」の向きになる。yがこの値より小さければ（十分に下向きなら）、上に乗っているとみなす
    private Transform rootTransform;

    void Start()
    {
        rootTransform = transform.parent;

        if (rootTransform == null)
        {
            Debug.LogError($"{gameObject.name} の親オブジェクト (Root) が見つかりません。階層構造を確認してください。");
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        // 接触したオブジェクトが「Rigidbody」を持っていない場合は何もしない
        if (!collision.gameObject.TryGetComponent<Rigidbody>(out _)) return;

        for (int i = 0; i < collision.contactCount; i++)
        {
            Vector3 normal = collision.GetContact(i).normal;

            // 乗ってきたオブジェクトの親を、
            // 自分（床の子オブジェクト）ではなく、親のRootにする
            if (normal.y < passengerNormalThreshold)
            {
                collision.transform.SetParent(rootTransform);
                return;
            }
        }
    }

    void OnCollisionExit(Collision collision)
    {
        // 床から離れたオブジェクトの親が、Rootだった場合は親子関係を解除する。
        if (collision.transform.parent == rootTransform)
        {
            collision.transform.SetParent(null);
        }
    }
}