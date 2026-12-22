<p align="center">
  <a href="README.md"><img alt="한국어 (현재 문서)" src="https://img.shields.io/badge/%ED%95%9C%EA%B5%AD%EC%96%B4-%ED%98%84%EC%9E%AC%20%EB%AC%B8%EC%84%9C-1f6feb?style=for-the-badge"></a>
  <a href="README.en.md"><img alt="English" src="https://img.shields.io/badge/English-Read%20in%20English-6e7681?style=for-the-badge"></a>
</p>

### ⚠️ IMPORTANT NOTICE / DISCLAIMER

- **Original Author:** SleepingPills
- **Original Repository:** HollywoodGraphics
- **Original Link:** https://github.com/SleepingPills/HollywoodGraphics
- **License:** MIT
- **This Port By:** R_F (danyhappy564-cmyk) — unofficial, AI-assisted port. Not affiliated with or endorsed by the original author.

1. **Reflection & Take-Downs:** I deeply reflect on the ECOT incident. As an AI-assisted "vibe coder," I will immediately delete files if the original authors ask.
2. **No Re-Distribution:** These ported builds are unverified, temporary fixes. Please do NOT re-upload or share them anywhere else.
3. **Do Not Pester Original Authors:** Never report bugs or pester original modders regarding issues from my unofficial ports.
4. **Full Credit & Respect:** I will always credit original creators on GitHub and prioritize their decisions above all else.
5. **Support Original Creators:** Instead of using my ports, please visit the original authors' Forge pages to leave kind words or tips.

---

## 변경 이력

전체 변경 이력 2개는 [`changelog/`](changelog/) 폴더에 10개씩 나눠 있습니다 (번호가 클수록 최신, 최신 파일: [`CHANGELOG-001.md`](changelog/CHANGELOG-001.md)). 릴리즈별 요약은 [Releases](../../releases).

# HollywoodGraphics

게임의 **후처리 그래픽**을 조절하는 클라이언트 모드입니다. 빛 번짐, 그늘, 렌즈 먼지, 풀이 보이는 거리를 F12에서 바꿉니다. 서버 모드는 없습니다.

**현재 기준 SPT 5.0**

SPT 4.1을 쓰시면 [이전 판(fix1)](https://github.com/danyhappy564-cmyk/HollywoodGraphics-zzap--Bootleg-/releases/tag/fix1)을 받으십시오. 소스는 [`4.1` 브랜치](https://github.com/danyhappy564-cmyk/HollywoodGraphics-zzap--Bootleg-/tree/refs/heads/4.1)에 있습니다.

원작: [SleepingPills/HollywoodGraphics](https://github.com/SleepingPills/HollywoodGraphics) (MIT). 설계와 그림은 전부 원작자의 것이고, 이 포크는 새 렌더러에서 돌아가도록 게임과 닿는 부분을 다시 쓴 것입니다.

## 기능

| 기능 | 무엇을 바꾸나 |
|---|---|
| 빛 번짐(Bloom) | 전체 세기, 어두운·중간·밝은·아주 밝은 부분별 세기, 렌즈 먼지, 가로로 긴 빛줄기 |
| 그늘(Ambient Occlusion) | 세기, 반경, 주변 색 묻어남. 야간투시경을 켠 동안에는 자동으로 꺼집니다 |
| 풀·잔해 | 맵마다 보이는 거리와 밀도 |
| 등불 번짐 | 맵에 놓인 등의 번짐 세기와 크기 |
| 모션 블러 | 켜기·끄기, 세기(셔터 각도). 처음에는 꺼져 있습니다 |

맵마다 따로 저장되는 값은 풀 거리·밀도와 빛 번짐 배수입니다. 레이드에 들어가면 그 맵의 값이 적용되고, 레이드 중에 바꿔도 바로 반영됩니다.

## 설치

zip을 게임 폴더에 풉니다.

```
BepInEx/plugins/HollywoodGraphics/HollywoodGraphics.dll
BepInEx/plugins/HollywoodGraphics/bloom/LensDust4A.png 등 10장
```

이전 버전의 설정 파일이 있으면 처음 한 번 기본값으로 되돌립니다. 값의 뜻이 달라졌기 때문입니다.

**Amand's Graphics와는 함께 쓸 수 없습니다.** 같은 후처리를 건드리므로 그 모드가 있으면 이 모드는 스스로 꺼집니다.

## 설정 (F12)

| 묶음 | 자주 쓰는 값 |
|---|---|
| `01. Ambient Occlusion` | `AO Override`(켜기), `AO Intensity`(세기), `AO Color Bleed Enabled`(색 묻어남) |
| `02. Lights` | `Env. Light Flare Intensity`, `Env. Light Flare Size`. 다음 레이드부터 적용 |
| `03. Bloom v1` | `Master Bloom Intensity`(전체 세기), `Use Lens Dust`(렌즈 먼지), `Lens Dust Texture`(먼지 그림 이름), `Use Anamorphic Flare`(가로 빛줄기) |
| `04. General` | `Motion Blur Enabled`, `Motion Blur Intensity` |
| `04. Map: 맵 이름` | `Enable LOD`(풀 설정 켜기), `Detail Cull`(보이는 거리 배수), `Detail Density`(밀도), `Bloom Mult`(빛 번짐 배수) |

먼지 그림은 `bloom` 폴더의 파일 이름을 적습니다. 직접 만든 PNG를 넣고 그 이름을 적어도 됩니다.

## 새 렌더러의 한계

- 별 모양 플레어와 모션 블러 품질(표본 수) 설정은 새 렌더러에 해당 기능이 없어 뺐습니다.
- 풀 밀도는 게임 최대치가 1이라, 1보다 크게 적어도 1과 같습니다. 보이는 거리는 그대로 늘어납니다.

## 직접 빌드

```
dotnet build HollywoodGraphics/HollywoodGraphics.csproj -c Release
```

.NET 10 SDK만 있으면 됩니다. `release/`에 zip이 만들어집니다. 먼지 그림은 용량이 커서 저장소에 없으므로, 필요하면 원작 배포본의 PNG를 `assets/bloom/`에 넣고 빌드합니다.

## 라이선스

MIT. 저작권은 원작자 SleepingPills에게 있습니다. 전문은 [LICENSE](LICENSE)에 있습니다.
