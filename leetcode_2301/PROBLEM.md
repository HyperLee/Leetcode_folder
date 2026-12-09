# 2301. Match Substring After Replacement

給定兩個字串 `s` 和 `sub`。你可以依照 `mappings` 提供的規則替換 `sub` 裡的字元。題目要判斷替換後的 `sub` 能否完整出現在 `s` 的一段連續位置中。[LeetCode 官方題目](https://leetcode.com/problems/match-substring-after-replacement/)

## 輸入與替換規則

- `s` 是要在其中尋找子字串的原始字串。
- `sub` 是可以替換部分字元的字串。
- `mappings[i] = [old, new]` 表示如果 `sub` 的某個位置原本是 `old`，就可以把該位置的字元換成 `new`。例如 `["o","0"]` 只允許將字母 `o` 換成數字 `0`。
- `sub` 的每個位置可以保留原字元，也可以套用一條規則替換一次。即使有 `a → b` 和 `b → c` 兩條規則，同一個位置也無法從 `a` 經由 `b` 變成 `c`。同一條規則可以用在不同位置。

## 要回傳什麼？

子字串是由原字串中一段**連續且非空**的字元組成的字串。如果替換零個或多個位置後，整個 `sub` 能成為 `s` 的子字串，就回傳 `true`。如果無法做到，就回傳 `false`。若原本的 `sub` 已經出現在 `s` 中，零次替換就足夠。

## 輸入限制

- `1 <= sub.length <= s.length <= 5000`
- `0 <= mappings.length <= 1000`
- 每筆 `mappings[i]` 恰有兩個字元，且 `old != new`。
- `s`、`sub` 和 `mappings` 中的字元只包含大小寫英文字母和數字。比對時區分大小寫。

## 官方範例

### 範例 1

```text
s = "fool3e7bar"
sub = "leet"
mappings = [["e","3"],["t","7"],["t","8"]]
輸出 = true
```

把 `leet` 的第一個 `e` 換成 `3`，保留第二個 `e`，再把 `t` 換成 `7`，得到 `l3e7`。它連續出現在 `s` 中（`foo`**`l3e7`**`bar`），所以回傳 `true`。

### 範例 2

```text
s = "fooleetbar"
sub = "f00l"
mappings = [["o","0"]]
輸出 = false
```

`s` 開頭是 `fool`，而 `sub` 是 `f00l`。要讓兩者相同，必須把 `sub` 中的兩個數字 `0` 都換成字母 `o`，但唯一的規則方向是 `o → 0`。`sub` 的字元都無法套用這條規則，而 `s` 裡也沒有 `f00l`，所以回傳 `false`。

### 範例 3

```text
s = "Fool33tbaR"
sub = "leetd"
mappings = [["e","3"],["t","7"],["t","8"],["d","b"],["p","b"]]
輸出 = true
```

把 `leetd` 裡的兩個 `e` 都換成 `3`，把 `d` 換成 `b`，並保留 `l` 和 `t`，得到 `l33tb`。它連續出現在 `s` 中（`Foo`**`l33tb`**`aR`），所以回傳 `true`。
