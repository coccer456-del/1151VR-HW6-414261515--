# 1151VR-HW6-414261515--
<img width="868" height="488" alt="image" src="https://github.com/user-attachments/assets/54f990b5-7f37-4451-bb86-c449083c890b" />

https://youtu.be/GOOchxJSvZU

https://github.com/coccer456-del/1151VR-HW6-414261515--

# 製作流程和相關操作

## 九宮格及場景建立

這次主要利用AI協助撰寫程式，再透過Unity內建的3D物件組合成籐籃、蘋果及炸彈。九宮格則利用兩層for迴圈建立，每格中心相距2個單位。

## 籐籃的移動與位置限制

這邊比較重要的是如何讓籐籃移到每格中央，而不是停在兩格之間。

```csharp
p.x = Mathf.Round(hit.x / cell) * cell;
p.z = Mathf.Round(hit.z / cell) * cell;
```

cell為每格間距(2)，例如點擊位置x = 1.6，除以2再四捨五入，最後乘回2就會得到x = 2。

```csharp
p.x = Mathf.Clamp(p.x + dx * cell, -cell, cell);
p.z = Mathf.Clamp(p.z + dz * cell, -cell, cell);
transform.position = p;
```

利用Clamp限制x及z的範圍，使籐籃只能在-2、0、2的座標上移動。

這次比較麻煩的是新版Input System的相容性，後來改用Keyboard.current接收鍵盤輸入。

## 掉落物的生成及碰撞

先將Apple及Bomb製作成Prefab，掛上Rigidbody、Collider及Tag，再利用Factory隨機生成物品。

```csharp
new Vector3(Random.Range(-1, 2) * cell,
            height, Random.Range(-1, 2) * cell)
```

Random.Range(-1, 2)只會產生-1、0、1，乘上cell後就是九宮格的中心座標。

```csharp
Random.value < BombRate ? bomb : apple
```

如果BombRate為0.15，就有15%的機率生成炸彈。

```csharp
void OnTriggerEnter(Collider other)
// 進入籐籃的Trigger後取得DropItem
director.AddScore(item.CompareTag("Bomb") ? -2 : 1);
```

透過Tag判斷，如果是炸彈就扣2分，否則加1分。另外利用collected這個bool變數避免同一個物件被重複計算分數。

## 遊戲難度的調整

Director負責更新時間及分數，遊戲共60秒，每20秒提高一次難度。

| 參數 | Level 1 | Level 2 | Level 3 |
|---|---|---|---|
| Interval | 1.3秒 | 1秒 | 0.7秒 |
| Speed | 2.5 | 3.5 | 4.5 |
| BombRate | 15% | 25% | 35% |

第一關主要讓玩家熟悉操作，所以掉落速度及炸彈比例都比較低。第二關開始縮短生成間隔並提高掉落速度。第三關則再增加炸彈的比例。

我覺得只增加掉落速度變化不大，所以同時調整這三個參數，讓玩家還要判斷哪些物品要接、哪些要避開。
