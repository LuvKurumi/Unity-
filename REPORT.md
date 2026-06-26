# Project 2 Report

**English** | [中文版](#项目报告中文版)

This report documents the evaluation plan, evaluation results, and the custom
shaders and special effects developed for the game **Kitchen Adventure**. The
Game Design Document (GDD) is maintained in [README.md](README.md).

## Table of Contents

- [Evaluation Plan](#evaluation-plan)
- [Evaluation Report](#evaluation-report)
- [Shaders and Special Effects](#shaders-and-special-effects)
- [Summary of Contributions](#summary-of-contributions)
- [References and External Resources](#references-and-external-resources)

## Evaluation Plan
### Overview
This evaluation primarily tests the playability, fun factor, and potential shortcomings of the game “Kitchen Adventure” developed by our team. The evaluation relies on observational methods and querying techniques to understand player behavior.

We aim to evaluate:
1. Ease of control.
2. Game clarity.
3. Enjoyment and engagement. 

Based on the assessment results from the above aspects, we will refine the game's shortcomings and deliver a better gaming experience to players.
### Evaluation Plan
#### 1. Observational method
The team employed “think-aloud” and “post-task walkthrough” methodologies. Team members observed and documented participants' gameplay sessions. The participants are asked to verbalize their thoughts during play. Observers recorded instances of abnormal behavior and confusion points. After playing, observers will discuss specific moments. By observing and documenting gameplay, we can gain insight into players' authentic gaming experiences and identify real usability problems without interrupting flow.
#### 2. Query Technique
The team conducts semi-structured interviews with participants. The team will ask questions such as, “Which part of the game do you find tedious or boring?” and “Are the game controls intuitive?”. The team will also employ questionnaires. Following the interviews, participants are asked to complete the questionnaires.

Using semi-structured interviews, the team could tailor questions to specific objectives while probing for deeper insights through follow-up inquiries.
### Participants
#### 1. Qualifying Criteria
Ages 18-27, with an interest in cartoon-style and puzzle-solving/level-based games. Participants must have experience playing similar games and be unaware of the content being developed by our team.
#### 2. Recruitment Method
Approach random passersby on campus or friends nearby who meet the criteria.
### Data Collection
| Data Type      | Tool             | 
|----------------|------------------|
| Notes          | Paper note sheet | 
| Score          | Game logs        | 
| Interview      | Interview form   | 
| Questionnaires | Question sheet   | 
### Data Analysis
Conduct a comprehensive assessment of participants' game records to identify common issues.
### Timeline
| Time           | works to do                             | 
|----------------|-----------------------------------------|
| Week 8         | Prepare test content and questionnaires | 
| Week 9         | Execute evaluation plan                 | 
| Week 10        | Analyze data and improve game           | 
### Responsibilities
| Tasks                  | Members                   | 
|------------------------|---------------------------|
| Querying technique     | Team Member B & Team Member A | 
| Data analysis          | All members               | 
| Implement improvements | All members               |
| Observational method   | Team Member C & **Yize Lin** | 


## Evaluation Report
#### Observational Method
To evaluate the usability and gameplay experience. We invited five participants to play the game individually. Our team members recorded all sessions. After gameplay, all participants completed a questionnaire. The questions were focused on the difficulty, enjoyment, and some advice.

During the observation, all participants were given the following five tasks:
1. Move the camera and main characters
2. Pause and resume the game
3. Try to unlock the third door
4. Complete the jumping puzzle challenge
5. Try to get the cheese

The questionnaire is as follows:
1. Player Control felt responsive and intuitive. (1-5)
2. The camera shows important areas. (1-5)
3. The game provides clear hints. (1-5)
4. The game is enjoyable. (1-5)
5. The player’s animation enhances gameplay experience. (1-5)
6. What part of the game did you find most challenging?
7. Do you have any suggestions for improvement?

After organising and coding the observation record, we analysed the data using thematic analysis. Combining the results with the questionnaire, we identified several design and implementation issues and made improvements accordingly.

#### Questionnaire Results

| No. | Mean | Identified Issues                                                             |
|-----|------|-------------------------------------------------------------------------------|
| Q1  | 4.2  | Feels smooth, but sometimes too easy to control.                              |
| Q2  | 2.5  | The camera can’t show all area and impact gameplay experience.                |
| Q3  | 3.0  | Insufficient hints and the player doesn’t know what to do                     |
| Q4  | 4.0  | Cute idea. Love being a mouse in a giant kitchen                              |
| Q5  | 2.8  | Animation is fun at first, but becomes unnecessary after playing for a while. |

#### Observation record

| Theme                   | Identified Issues                                                                                                                                                                                                                                              | 
|-------------------------|----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| Move main characters    | Most participants tried to move the camera when they couldn’t see clearly. They tried to find out how to move the camera by reading the guide. This happened multiple times, and the participants kept complaining about this during gameplay.                 | 
| Path hints              | Four participants were stuck while searching for the path to the outer area. They did not realise there was a valid path to cross the gap. They searched around the kitchen and expressed their impatience and nervousness.                                    | 
| Third door unlock issue | Most participants were stuck in the third door. If a food item was accidentally pushed out of the map, it disappeared, making it impossible to open the door. Participants at this point displayed anxiety, and we had to pause the observation.               | 
| Third door visual       | Most participants showed confusion when they tried to open the third door. They couldn’t understand the logic behind the platform and the food. They paused several times at this part and wasted lots of time.                                                |
| Jump Animation          | Three participants expressed delight and found the backflip animation during jumps fun at the beginning. However, as the game progressed and frequent jumping was required, they felt that the constant flipping caused mild dizziness and seemed unnecessary. |

#### Improvement

##### 1. Fix Camera movement

At first, we tried fixing the camera’s position and angle relative to the map while rotating the game map itself. Then we changed the camera system so that it now follows the player and allows rotation and angle adjustment through key input.

##### 2. Add more hints to the hidden path

A hint arrow graphic has been added at the entrance of the path, which appears when the player gets close.

##### 3. Add a respawn mechanism

At first, some important food will disappear when it drops off the map. We added a respawn mechanism so that special food items will automatically return to their starting position if they fall off the map.

##### 4. Reduce unnecessary animation

We adjusted the animation trigger logic. Previously, the animation would continue playing if the jump (Space) key was held down. After modification, the animation now only plays once when the key is first pressed, and holding the key no longer repeats it.

##### 5. Add more explicit relationships between NPCs and platforms

We add this kind of color relationship to NPCs and platforms so that players will know which NPC can open the corresponding platform.



## Shaders and Special Effects

### FoodOutline Shader

![img.png](Images/foodshader.GIF)

#### Overview
The `FoodOutline` shader creates a glowing outline effect around interactive 3D objects (food items, pickups, power-ups) to provide clear visual feedback to players when they approach collectible items.

#### Shader Type
**Vertex/Fragment Shader** - A traditional custom shader written in HLSL/CG code that provides precise control over vertex manipulation and rendering passes.

**Key Technical Features:**

- **Vertex Expansion**: Transforms vertex positions along normal direction in view-space, ensuring consistent outline width regardless of camera angle
- **Cull Front**: Renders only back-facing triangles to create the outline effect
- **View-Space Transformation**: Ensures uniform outline thickness from any viewing angle
- **Optimized Design**: Single pass eliminates unnecessary rendering overhead

#### Rationale

Vertex/Fragment Shader has precise vertex manipulation required for the outline expansion effect, the shader is designed single pass due to it is applied to a child object that only needs to render the outline.
Cull Front only render the expanded back faces and it is needed for the outline effect.

#### Customizable Properties
- `OutlineColor`: Glow color (default: golden yellow)
- `OutlineWidth`: Thickness of outline (Range: 0.0-0.1)
- `OutlineIntensity`: Brightness of outline (Range: 0.0-2.0)

### ToonShading Shader

![img.png](Images/Toonshader.GIF)

#### Overview
The `ToonShading` shader creates a cel-shaded cartoon appearance with rim lighting for characters and objects. It produces distinct lighting bands, edge highlights, and stylized specular reflections that match the game's cartoon aesthetic, inspired by Tom & Jerry style animation.

#### Shader Type
**Vertex/Fragment Shader** - A custom CG/HLSL shader with full control over the rendering pipeline, implementing toon-stepped lighting calculations and rim detection entirely on the GPU.

**Key Technical Features:**

- **Cel-Shaded Lighting**: Uses custom `toonStep()` function with `smoothstep()` to create discrete lighting bands instead of smooth gradients, achieving the signature cartoon look
- **Rim Lighting**: Calculates edge detection using `1.0 - dot(viewDir, normal)` to highlight character silhouettes, making them stand out against backgrounds
- **Toon Specular**: Implements Blinn-Phong specular model with stepped thresholding for stylized highlights

#### Rationale

- The shader provides precise control over lighting calculations needed for the toon-stepping effect, and it allows custom rim lighting implementation based on view direction.
- All lighting calculations occur on the GPU in parallel, and a single forward rendering pass (plus shadow casting)
-The toon shader directly supports the game's cartoon aesthetic as described in the GDD. By creating sharp light/shadow transitions and silhouette highlights, characters appear as if drawn in an animated style, enhancing the kitchen adventure's playful atmosphere.

### Particle System - Magical Teleportation Circle

#### Location
StartScene -> MainPlayer ->magic

#### Overview
This particle system is disabled at the start of the game. When the player triggers the teleportation crystal, the particle system is activated and deactivated via script control. This particle system consists of two particle emitters to simulate the effect of a teleportation array.

![img.png](Images/teleportation.GIF)

##### 1. Magical Circle:

**Purpose:** The display of the teleportation array gradually expands, rotating until it vanishes.

**Key Attributes:**

- **Start Size:** Gradually expanding linearly through size over life.
- **Rotation Over Life:** Angular velocity set to 90 degrees/second
- **Emission rate over time:** 1.02
- **Lifetime:** 1.02

##### 2. Magical Spark:

**Purpose:** A magical flash erupts from the ground during the teleportation display.

**Key Attributes:**
- **Shape:** Cone
- **Start Size:** 0.16
- **Start Speed:** 5, Simulated energy rapidly rises.
- **Emission Rate Over Time:** 7.24

#### The Use of Randomness

By randomising the velocity and size of ascending particles, the simulation achieves a dynamic flash effect. This avoids the artificiality of static illumination. This approach better conveys the release of energy during teleportation.

#### Rationale

The magical teleportation array fits perfectly with the game's magical realism theme. In this game, characters utilise magic crystals for teleportation; joining a magic teleportation array also establishes a connection with the magic crystal. In this game, characters utilise magic crystals for teleportation; joining a magic teleportation array also establishes a connection with the magic crystal. By introducing the rotation and gradual expansion of the magic circle, the teleportation process is rendered more lifelike. Randomly emitted vertical flash particles, representing the gradual dissipation of magic, evoke an air of mystery.


## Summary of Contributions

| Team Member      | Contributions                                                                                       |
|-----------------|-------------------------------------------------------------------------------------------------------|
| Team Member A    | - Search for high-quality art assets, models, and music resources.                                     |
|                  | - Responsible for the player control components, ensuring the player model plays correct animations during interactions. |
|                  | - Seach sound effect and background music, and coding to implement them in the game.     |
| Team Member B    | - Build and design basic level scenes.                                                                |
|                  | - Script development for player movement, camera, and various interactable objects.                   |
|                  | - Search for usable basic models for scene construction.                                              |
| **Yize Lin**     | - Build and design basic level scenes.                                                                |
|                  | - Script development for player movement, camera, and various interactable objects.                   |
|                  | - Code debugging and optimization.                                                                    |
|                  | - Development of shaders                                                                  |
| Team Member C    | - Team leader: plan timelines, assign tasks, organize communication, and manage team workflow.        |
|                  | - UI design and implementation                                                                        |
|                  | - gameplay video editing and recording                                                                |
|                  | - Report writing                                                                                      |
|                  | - Development of particle systems and melting effect shader                                           |

## References and External Resources

https://kenney.nl/assets/ui-pack-pixel-adventure

https://kenney.nl/assets

https://assetstore.unity.com/packages/2d/textures-materials/50-perlin-particle-textures-part-3-307535

https://assetstore.unity.com/packages/3d/characters/animals/quirky-series-free-animals-pack-178235

https://assetstore.unity.com/zh-CN/search#q=skybox

https://www.aigei.com/s?q=%E6%8C%89%E9%92%AE%E7%B1%BB&type=sound

https://www.aigei.com/s?type=sound&q=%E7%88%AA%E5%AD%90%E6%8C%A0%E5%A3%B0

https://www.aigei.com/s?type=sound&q=%E8%B7%B3%E8%B7%83%E5%A3%B0%E9%9F%B33

---

# 项目报告（中文版）

[English](#project-2-report) | **中文**

## 目录

- [评估计划](#评估计划)
- [评估报告](#评估报告)
- [着色器与特效](#着色器与特效)
- [贡献总结](#贡献总结)
- [参考与外部资源](#参考与外部资源)

## 评估计划

### 概述
本次评估主要测试我们团队开发的游戏《Kitchen Adventure（厨房冒险）》的可玩性、趣味性以及潜在不足。评估依赖观察法与询问法来理解玩家行为。

我们旨在评估：
1. 操作的易用性；
2. 游戏的清晰度；
3. 趣味性与投入度。

根据上述方面的评估结果，我们将改进游戏的不足，为玩家带来更好的游戏体验。

### 评估方法
#### 1. 观察法
团队采用"出声思考（think-aloud）"与"任务后回顾（post-task walkthrough）"方法。团队成员观察并记录参与者的游玩过程，参与者被要求在游玩时说出自己的想法。观察者记录异常行为与困惑点，游玩结束后与参与者讨论具体时刻。通过观察与记录游玩过程，我们能够在不打断玩家心流的情况下，洞察其真实的游戏体验并发现实际的可用性问题。

#### 2. 询问法
团队对参与者进行半结构化访谈，会提出诸如"你觉得游戏哪个部分枯燥或无聊？""游戏操作是否直观？"等问题，并辅以问卷调查。访谈结束后，参与者被要求填写问卷。通过半结构化访谈，团队既能针对具体目标定制问题，又能通过追问挖掘更深层的见解。

### 参与者
#### 1. 筛选标准
年龄 18–27 岁，对卡通风格及解谜/闯关类游戏感兴趣。参与者须有游玩同类游戏的经验，且不了解我们团队正在开发的内容。
#### 2. 招募方式
在校园内随机邀请路人，或邀请符合标准的身边朋友。

### 数据收集
| 数据类型 | 工具 |
|----------|------|
| 笔记 | 纸质记录表 |
| 分数 | 游戏日志 |
| 访谈 | 访谈表 |
| 问卷 | 问卷表 |

### 数据分析
对参与者的游戏记录进行全面评估，找出共性问题。

### 时间线
| 时间 | 待办工作 |
|------|----------|
| 第 8 周 | 准备测试内容与问卷 |
| 第 9 周 | 执行评估计划 |
| 第 10 周 | 分析数据并改进游戏 |

### 职责分工
| 任务 | 成员 |
|------|------|
| 询问法 | Team Member B 与 Team Member A |
| 数据分析 | 全体成员 |
| 实施改进 | 全体成员 |
| 观察法 | Team Member C 与 **Yize Lin** |

## 评估报告

#### 观察法
为评估可用性与游玩体验，我们邀请了五名参与者各自单独游玩，团队成员记录了全部过程。游玩结束后所有参与者填写问卷，问题聚焦于难度、趣味性以及一些建议。

观察过程中，所有参与者都被赋予以下五项任务：
1. 移动摄像机与主角；
2. 暂停并恢复游戏；
3. 尝试解锁第三道门；
4. 完成跳跃解谜挑战；
5. 尝试获得奶酪。

问卷如下：
1. 玩家操作灵敏且直观。（1–5 分）
2. 摄像机能展示重要区域。（1–5 分）
3. 游戏提供清晰的提示。（1–5 分）
4. 游戏有趣。（1–5 分）
5. 玩家动画提升了游玩体验。（1–5 分）
6. 你觉得游戏哪个部分最具挑战性？
7. 你有任何改进建议吗？

在整理并编码观察记录后，我们采用主题分析法分析数据。结合问卷结果，我们识别出若干设计与实现问题，并据此做出改进。

#### 问卷结果
| 题号 | 均值 | 识别出的问题 |
|------|------|--------------|
| Q1 | 4.2 | 操作流畅，但有时过于容易控制。 |
| Q2 | 2.5 | 摄像机无法展示全部区域，影响游玩体验。 |
| Q3 | 3.0 | 提示不足，玩家不知道该做什么。 |
| Q4 | 4.0 | 创意可爱，喜欢在巨大厨房里扮演老鼠。 |
| Q5 | 2.8 | 动画一开始有趣，但玩一段时间后显得多余。 |

#### 观察记录
| 主题 | 识别出的问题 |
|------|--------------|
| 移动主角 | 大多数参与者在看不清时会尝试移动摄像机，并通过阅读指引寻找移动摄像机的方法。这种情况多次出现，参与者在游玩中不断抱怨。 |
| 路径提示 | 四名参与者在寻找通往外部区域的路径时受阻，没有意识到存在可以跨越缺口的有效路径，在厨房里四处搜寻并表现出不耐烦与紧张。 |
| 第三道门解锁问题 | 大多数参与者卡在第三道门。若食物道具不小心被推出地图就会消失，导致无法开门。参与者此时表现出焦虑，我们不得不暂停观察。 |
| 第三道门视觉问题 | 大多数参与者在尝试开第三道门时表现出困惑，无法理解平台与食物之间的逻辑，在此处多次停顿、浪费大量时间。 |
| 跳跃动画 | 三名参与者一开始对跳跃时的后空翻动画表示喜爱并觉得有趣。但随着游戏推进、需要频繁跳跃，他们觉得不断翻转导致轻微眩晕且显得多余。 |

#### 改进措施

##### 1. 修复摄像机移动
最初我们尝试固定摄像机相对地图的位置与角度，转而旋转游戏地图本身。后来我们改为摄像机跟随玩家，并允许通过按键输入进行旋转与角度调整。

##### 2. 为隐藏路径增加更多提示
在路径入口添加了提示箭头图形，当玩家靠近时显现。

##### 3. 增加重生机制
最初一些重要食物掉出地图后会消失。我们增加了重生机制，使特殊食物道具掉出地图后会自动回到初始位置。

##### 4. 减少不必要的动画
我们调整了动画触发逻辑。此前按住跳跃（空格）键时动画会持续播放；修改后，动画仅在首次按下时播放一次，按住不再重复。

##### 5. 明确 NPC 与平台之间的关系
我们为 NPC 与平台添加了颜色对应关系，让玩家知道哪个 NPC 能开启对应的平台。

## 着色器与特效

### FoodOutline 描边着色器
#### 概述
`FoodOutline` 着色器为可交互的 3D 物体（食物、拾取物、能力道具）创建发光描边效果，在玩家靠近可收集物品时提供清晰的视觉反馈。

#### 着色器类型
**顶点/片元着色器**——用 HLSL/CG 编写的传统自定义着色器，可精确控制顶点操作与渲染通道。

**关键技术特性：**
- **顶点扩张**：在视图空间中沿法线方向变换顶点位置，确保描边宽度不受摄像机角度影响而保持一致。
- **正面剔除（Cull Front）**：仅渲染背面三角形以形成描边效果。
- **视图空间变换**：确保从任意视角看描边厚度均匀。
- **优化设计**：单通道渲染，消除不必要的渲染开销。

#### 设计理由
顶点/片元着色器具备描边扩张所需的精确顶点操作能力；由于该着色器应用于只需渲染描边的子物体，因此设计为单通道。正面剔除仅渲染扩张后的背面，是描边效果所必需的。

#### 可自定义属性
- `OutlineColor`：发光颜色（默认金黄色）
- `OutlineWidth`：描边厚度（范围 0.0–0.1）
- `OutlineIntensity`：描边亮度（范围 0.0–2.0）

### ToonShading 卡通着色器
#### 概述
`ToonShading` 着色器为角色与物体创建带边缘光的卡通赛璐珞渲染效果，产生分明的光照分层、边缘高光与风格化的高光反射，契合游戏的卡通美学，灵感源自《猫和老鼠》风格的动画。

#### 着色器类型
**顶点/片元着色器**——完全控制渲染管线的自定义 CG/HLSL 着色器，在 GPU 上完整实现卡通分阶光照计算与边缘检测。

**关键技术特性：**
- **赛璐珞光照**：使用自定义 `toonStep()` 函数配合 `smoothstep()`，创建离散的光照分层而非平滑渐变，实现标志性的卡通外观。
- **边缘光**：使用 `1.0 - dot(viewDir, normal)` 进行边缘检测以突出角色轮廓，使其在背景中脱颖而出。
- **卡通高光**：实现带阶梯阈值的 Blinn-Phong 高光模型，呈现风格化高光。

#### 设计理由
- 该着色器对卡通分阶效果所需的光照计算提供精确控制，并允许基于视角方向自定义边缘光实现。
- 所有光照计算在 GPU 上并行进行，采用单次前向渲染通道（加阴影投射）。
- 卡通着色器直接支持 GDD 中描述的卡通美学。通过创造分明的明暗过渡与轮廓高光，角色看起来如同动画手绘，增强了厨房冒险的趣味氛围。

### 粒子系统——魔法传送阵
#### 位置
StartScene -> MainPlayer -> magic

#### 概述
该粒子系统在游戏开始时处于禁用状态。当玩家触发传送水晶时，通过脚本控制激活与停用。该粒子系统由两个粒子发射器组成，用于模拟传送阵效果。

##### 1. 魔法圆环
**用途：** 传送阵的展示，逐渐扩大并旋转，直至消失。

**关键属性：**
- **起始大小：** 在生命周期内沿尺寸线性逐渐扩大。
- **生命周期内旋转：** 角速度设为 90 度/秒。
- **随时间发射率：** 1.02
- **生命周期：** 1.02

##### 2. 魔法火花
**用途：** 传送展示期间从地面迸发的魔法闪光。

**关键属性：**
- **形状：** 锥形
- **起始大小：** 0.16
- **起始速度：** 5，模拟能量快速上升。
- **随时间发射率：** 7.24

#### 随机性的运用
通过随机化上升粒子的速度与大小，模拟实现了动态闪光效果，避免了静态照明的人工感，更好地传达了传送时能量释放的过程。

#### 设计理由
魔法传送阵与游戏的魔幻现实主题完美契合。本游戏中，角色利用魔法水晶进行传送；加入魔法传送阵也与魔法水晶建立了关联。通过引入魔法圆环的旋转与渐进扩张，传送过程被渲染得更加逼真。随机发射的垂直闪光粒子代表魔法的逐渐消散，营造出神秘氛围。

## 贡献总结

| 团队成员 | 贡献 |
|----------|------|
| Team Member A | 搜寻高质量美术资源、模型与音乐；负责玩家控制相关组件，确保玩家模型在交互时播放正确动画；搜寻并编码实现游戏中的音效与背景音乐。 |
| Team Member B | 搭建并设计基础关卡场景；开发玩家移动、摄像机及各类可交互物体的脚本；搜寻可用的基础场景模型。 |
| **Yize Lin** | 搭建并设计基础关卡场景；开发玩家移动、摄像机及各类可交互物体的脚本；代码调试与优化；着色器开发。 |
| Team Member C | 团队负责人：规划时间线、分配任务、组织沟通、管理团队工作流；UI 设计与实现；游戏视频剪辑与录制；报告撰写；粒子系统与融化效果着色器开发。 |

## 参考与外部资源
完整的外部资源与素材链接见上方英文版的 References 部分。












