# Game Design Document (GDD)

**English** | [中文版](#游戏设计文档gdd中文版)

### Table of contents

- [Game Overview](#game-overview)
- [Stroy](#story)
- [Roles](#Roles)
- [Gameplay and Mechanism](#Gameplay-and-Mechanism)
- [Levels and World design](#Levels-and-World-design)
- [Art & Audio](#Art-&-Audio)
- [User Interface](#User-Interface)
- [Technology and Tools](#technology-and-tools)
- [Team Communication, Timelines and Task Assignment](#team-communication-timelines-and-task-assignment)
- [Possible Challenges](#possible-challenges)
- [References](#references)


### Game Overview

The game is a top-down (See [Figure&nbsp;1](#fig1)) 3D kitchen adventure where the player controls a mouse trying to survive in a dangerous kitchen. There are several types of hazards (traps, hot stoves) that player must avoid, player need to solve light environmental puzzles to collect key items to reach the exit. The mouse can find foods that can give one-time special abilities and interact NPCs who offer small side quests with special rewards.

<a id = "fig1"></a>
![Figure 1](Images/cameraShow.gif)

*Figure 1: This is how camera moves*

The game is Action-Adventure game with puzzle sub-genre. Similar games such as Untitled Goose Game, Moss(See See [Figure&nbsp;2](#fig2)). 

<a id = "fig2"></a>
![Figure 2](Images/Moss.jpg)

*Figure 2: Moss [^1]*

We have combined the items give player one-time with gameplay (See [Figure&nbsp;3](#fig3)), which is more strategic, and NPC quest, these are the points make it different.

<a id = "fig3"></a>
![Figure 3](Images/JumpPower.gif)

*Figure 3: Player step on the pudding to gain the power of higher jumping*

The target audience are the casual players who enjoy cute animals, light puzzles and short challenges. Our game does not contain any violence and unproper scenes, so people at any age can play it. We designed it easy to test with classmates, young players.
The unique selling points are we have 
1.	item-based power up system that gives player different choices to finish the game.
2.	Optional NPC side quests with fascinating narratives
3.	Quick, replay able experience

### Stroy
In a quiet house, a proud householder has bought the finest cheese in the world — the Legendary Golden Cheese. To protect it, he carefully locks it away on the highest floor of his home, behind multiple doors and traps.

From a small crack in the wall, a pair of glowing eyes watches silently — it’s a clever little mouse, dreaming of tasting that legendary cheese.

To reach it, the mouse must climb floor by floor, solve puzzles, and survive the dangers of each level. Each floor is filled with oversized kitchen hazards, tricky platforms, and unexpected NPC encounters that block the way.

In the end, the mouse will face the final challenge — the last locked door that guards the fridge where the golden cheese rests.
Whether the mouse succeeds and enjoys the cheese, or gets caught by the householder, depends entirely on the player’s skill and courage.

### Roles
The Mouse (Player)
A daring and lovable thief mouse. He is smart and resourceful, living a long life in a kitchen full of dangers, but always dreaming of tasting the legendary golden cheese hidden in the highest level. Possessing curiosity and tenacity, he bravely navigates through traps and puzzles, advancing towards his dream door by door. During the journey, the mouse can also encounter other mice hidden throughout the house.
However, these companions will only offer their help after the player completes specific tasks or challenges — such as finding lost items，Once their conditions are met, they will assist the main mouse in progressing through new areas or unlocking doors
### Gameplay and Mechanism

#### Player Perspective
The game adopts a top-down third-person perspective, where the player views the game world from above the main character (a mouse). The camera follows the mouse as it moves, with slight shifts based on the mouse’s orientation, while maintaining a focus on the immediate surroundings. This perspective enables players to clearly observe nearby traps, NPCs, and cheese.  

To help distinguish the protagonist from other possible NPCs, the mouse may be customized with recognizable features such as a hat or shoes.

#### Controls
The player moves the mouse using the **W, A, S, and D** keys. The **Spacebar** is used for jumping, while the **E** key is used to interact with objects, such as moving items, opening doors, talking to NPCs, picking up items, or activating abilities. The arrow keys (**up, down, left, right**) are used to adjust the camera angle when needed. The control scheme is customizable in the settings menu.  

As the game does not feature combat or complex abilities, it emphasizes exploration and is designed to be accessible to players of all ages.

#### Level Design
The game is divided into multiple kitchen-themed levels (e.g., sink, dining table, refrigerator). Although the mouse starts near the cheese and the fridge, it cannot reach the cheese immediately due to a series of obstacles blocking the path. Each level offers different routes and environmental challenges:

- **Stove area**: hot pots, knives, and other kitchenwares (may be dangerous!)
- **Dining table**: complex layout and hidden paths

Players need to explore other levels to collect food, earning points while finding special items that grant abilities. After completing all levels, the mouse can use these abilities to overcome obstacles and finally reach the cheese.  

There are no hostile creatures; the challenge comes from navigating the environment, solving puzzles, and planning paths strategically.

#### Rating System
Each level serves as a training ground for the mouse to practice and gain new abilities needed to reach the ultimate goal – the Legendary Cheese. A level is considered completed once the mouse reaches the exit and activates the switch.  

#### Core Mechanics
- **Puzzle Elements**: Step on pressure plates or activate buttons to spawn or destroy objects. Some items grant temporary abilities to help solve puzzles, such as pudding, which increases jump height.
- **NPC Interactions**: Friendly NPCs offer hints or support through dialogue and actions.
- **Special Ability Items**:
  - **Chili Pepper**: melts obstacles when picked up.
  - **Lollipop**: automatically activates; grants temporary invincibility and immunity to the next damage taken.

#### Core Experience
•	A non-combat adventure focused on exploration and discovery.
•	Performance measured by time and exploration coverage.
•	Automatic checkpoint system: Failing a challenge returns the player to the most recent checkpoint.
•	Gameplay mechanics and level design closely reflect real-world kitchen environments, enhancing immersion.

For :
Level Name: Example: " Cheese Kitchen: Level 1 - Beginning ”
Brief Description: The theme of the first level is to familiarize yourself with the operation content, simple movement and interaction.
target: to let rat to get first cheese.

![img.png](images/img_2.png)

*Figure 4: scene example*

### Levels and World design:
This game is set in a cartoon-style 3D kitchen environment, where players observe the world from a top-down perspective. The camera always follows the player's mouse character as they move around the kitchen, collect cheese, and solve puzzles. The game screen scrolls smoothly as the player moves. The game consists of multiple levels, each representing an area of ​​the kitchen, such as the sink, stove, or storage room. Players navigate using the arrow keys or a controller, making the operation intuitive. Although there is no minimap, the levels are of moderate size and have clear visual guidance, making them easy to explore.
Different levels may contain different key elements: such as buttons, stools, etc. The mouse will use these elements to improve its efficiency in breaking through the levels.
#### Key Elements
| Names              | Object types       | Function / Role                               | Importance |
|-------------------|------------------|----------------------------------------------|------------|
| Cheese            | Collectible       | After obtaining, you can directly win        | Important  |
| Table             | Large Object      | Cannot be moved; serves as an obstacle      | -          |
| Pudding           | Special Item      | Scene item; provides temporary puzzle-solving abilities | -          |
| Chili Pepper      | Consumable Item   | Can be picked up to gain abilities (e.g., melt obstacles) | -          |
| Lollipop	        | Consumable Item	  | Provides a shield ability; automatically activates when taking damage, granting temporary immunity. | -  |
| Other Food        | Consumable Item   | Can be picked up for points or temporary abilities | -          |
| Hot Pan           | Hazardous Object  | Causes damage upon contact                    | -          |
| Interactable Device | Device          | Can be interacted with to switch levels     | -          |
| Friendly mouse     | Friendly NPC      | Harmless; can provide hints or support       | -          |
| Mouse (Player)    | Character         | The player-controlled main character         | Important  |


#### Physics：
The game uses a basic platforming physics system. The player character can move smoothly on the ground and jump onto high objects such as tables and cups.
Pushable objects such as wooden boxes have simple collision physics—they can be pushed and stop when hitting a wall, but they cannot be pulled. Gravity simulation is included for jumping and falling.

### Art & Audio
#### Art Style: 
Employs a cartoonish, humorous aesthetic. Primary references include the art styles of Tom and Jerry and Super Mario. Features exaggerated, comedic body language and anthropomorphic character designs.
Color palette centers on warm tones to cultivate a cozy, inviting kitchen atmosphere. Shapes utilize basic geometric forms to emphasize cartoon appeal. Textures lean toward chibi-style cartoon aesthetics, avoiding realism. Kitchen elements like cookware and tableware feature exaggerated “toy-like textures” (rubber-textured pots and pans, smooth countertops) to avoid overly oppressive realism. Game characters employ humorous design elements, such as large heads on small bodies and exaggerated expressions.

![img.png](images/img_3.png)

*Figure 5: kitchen [^2]*


![img_1.png](images/img_1.png)
*Figure 6: Sample mouse [^3]*


#### Sound and Music：
• Employ exaggerated, cartoon-like sound effects—such as the popping of balloons—to emphasize the cartoon aesthetic.
• Background music: Use lighthearted and cheerful melodies in main scenes, incorporating kitchen elements like cup clinking. When the player’s health is low, switch to tense, thrilling music with deep heartbeat rhythms.
• Added eating sound effects for the mouse. Since all in-game items provide positive effects, a cheerful “ding-dong” sound is played whenever the player collects an item, reinforcing a sense of reward and satisfaction.
• Added a low, deep sound effect when the player takes damage, enhancing the sense of impact and increasing player engagement during gameplay.
• Overall sound effects and music maintain a consistent comedic and cartoonish tone, fully aligned with the game’s art style.
Aigei sound sources[^5][^6][^7]

#### Assert:

| Website/Resource Library | URLs                                                                                                                                                                                                                                          |
|--------------------------|-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------| 
| FreeSound                | Dishes.wav (https://freesound.org/people/camilap.04/sounds/533497/)<br>Piano.wav (https://freesound.org/people/loopsesamplesdownload/sounds/532072/)<br>Industrial drum loops (https://freesound.org/people/looplicator/sounds/825599/)       | 
| Unity Assert Store       | Kitchen (https://assetstore.unity.com/packages/3d/props/toony-kitchen-ingredients-model-free-301805)                                                                                                                                          | 
| TurboSquid               | 3D pan frying (https://www.turbosquid.com/3d-models/low-poly-cartoon-pans-1200355)<br>Mouseputty (https://www.turbosquid.com/3d-models/mouseputty-184832)<br>Cheese (https://www.turbosquid.com/3d-models/piece-of-cheese-triangular-2195573) | 

#### User Interface
The UI design adopts a minimalist style with cartoon elements incorporated.
Health bar: Using cheese as the health bar icon

![img.png](images/img_4.png)
*Figure 7: Sample mouse [^4]*


Main Menu: A rat with the kitchen as its backdrop
Pause: Semi-transparent overlay with rounded buttons highlighting “Continue Game/Restart/Return to Main Menu”
Settings: Volume, Music Switch

### Technology and Tools
Unity   
The primary game engine used for building, testing, and deploying the game.  
Unity Hub: https://unity.com/unity-hub

GitHub  
Version control and collaboration platform to manage the project source code. It allows our team to track changes, branch features, and resolve conflicts effectively.

Visual Studio Code (VS Code)  
Lightweight, versatile code editor used to write and debug scripts (C#).  
VS Code : https://code.visualstudio.com

Adobe Photoshop (PS)  
For editing and creating 2D assets such as textures, UI elements, or icons.   
Adobe Photoshop: https://www.adobe.com/au/products/photoshop.html

### Team Communication, Timelines and Task Assignment
We will use Trello to assign and manage tasks, and hold team meetings twice a week via Zoom to discuss any issues and individual progress.
#### Project Timeline

| Date Range        | Phase                         | Task                                                                 |
|-------------------|-------------------------------|----------------------------------------------------------------------|
| Sep 15 – Sep 19   | Game Design & Setup           | Discuss and finalize the game’s background story, core gameplay mechanics, and art style.<br>Unity project and GitHub repository already set up. |
| Sep 20 – Sep 24   | Core Mechanics Implementation | Develop scripts for player movement, interactions, and damage/health systems. |
| Sep 25 – Sep 28   | Level Design & Scene Construction | Design the game map and build the scene in Unity. |
| Sep 29 – Oct 3    | Art Integration & Audio       | Apply art assets to design UI, optimize characters/maps, and add sound effects & background music. |
| Oct 4 – Oct 7     | Testing & Balancing           | Test the game, fix potential bugs, and adjust gameplay difficulty. |
| Oct 8 – Oct 12    | Prepare Playable Demo         | Ensure core mechanics and first levels are functional; package demo version. |
| Oct 13            | Evaluation Demo Deadline      | Deliver the playable version of the game. |
| Oct 14 – Oct 17   | Full Game Polishing           | Add remaining levels, refine UI, visuals, audio, and smooth gameplay. |
| Oct 18 – Oct 19   | Final Testing & Video Recording | Record gameplay video demonstrating game flow; test all levels and fix last-minute issues. |
| Oct 20            | Submit Game Play Video        | Submit final gameplay video for assessment. |
| Oct 27            | Evaluation and report      | Finish evaluation with participants and start update reports. Also improve the game design based on feedback. |
| Nov 5             | Final submission       | Follow the checklist, finish game testing, GDD & report documents. |


### Possible Challenges
The one-time item abilities will be hard to balance, player may use it to a wrong spot, or we give too many powers so that the adventure would be easy. Side quest needs a complex logic and how to make it not conflicts with the main flow. Save & Reset is also a point we need to focus on, to find a save point which appropriate to restart and not annoying to repeat play.

We also found certain difficulties about game duration and gameplay mechanics.
Overly complex mechanics or designs not only make the coding process challenging and time-consuming, but also make it difficult to control the overall playtime. Since the game should not exceed 10 minutes, and we cannot assume the player’s skill level. Because our game mainly focuses on jumping and puzzle-solving, we cannot dynamically adjust the difficulty through simple adjust values like damage/health numbers. Therefore, the balance must be adjusted carefully.

### Challenges and Strategies

Given the relatively high meeting frequency of twice per week, non-technical issues that require collective input are documented and brought up during group meetings for discussion and resolution.  
Minor technical problems are shared within the communication channel, where every member actively monitors updates and contributes to problem-solving.  
For complex or persistent technical challenges, they are discussed during meetings, and the team leader evaluates the situation to decide whether to reassign the task to another member or have two members collaborate on the same task to ensure timely progress.

Any modification not reviewed and approved by the entire team will be committed to a separate branch. After sufficient testing and verification, it will be merged into the main branch to avoid having too many concurrent sub-branches.  
Changes that do not affect gameplay content—such as documentation updates, model adjustments, or image resource modifications—can be made directly in the main branch.


### Current responsibilities and task execution
| Team Member      | Responsibilities                                                                                       |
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
|                  | - Review and audit tasks completed by other members.                                                 |
|                  | - Divide and assign parts of the GDD and reports; collect completed sections from team members and consolidate them. |
|                  | - Handle milestone submissions.                                                                       |
|                  | - Development of particles system.                                                                |

### References
[^1]: Source: [https://store.steampowered.com/app/846470/Moss/](https://store.steampowered.com/app/846470/Moss/)<br>
[^2]: Source: [https://assetstore.unity.com/packages/3d/props/toony-kitchen-ingredients-model-free-301805](https://assetstore.unity.com/packages/3d/props/toony-kitchen-ingredients-model-free-301805)<br>
[^3]: Source: [https://assetstore.unity.com/packages/3d/characters/animals/mouse-john-292448](https://assetstore.unity.com/packages/3d/characters/animals/mouse-john-292448)<br>

[^4]: Source: [https://www.turbosquid.com/3d-models/piece-of-cheese-triangular-2195573](https://www.turbosquid.com/3d-models/piece-of-cheese-triangular-2195573)

[^5]: source : [https://www.aigei.com/s?q=%E6%8C%89%E9%92%AE%E7%B1%BB&type=sound](https://www.aigei.com/s?q=%E6%8C%89%E9%92%AE%E7%B1%BB&type=sound)

[^6]: source : [https://www.aigei.com/s?type=sound&q=%E7%88%AA%E5%AD%90%E6%8C%A0%E5%A3%B0](https://www.aigei.com/s?type=sound&q=%E7%88%AA%E5%AD%90%E6%8C%A0%E5%A3%B0)

[^7]: source : [https://www.aigei.com/s?type=sound&q=%E8%B7%B3%E8%B7%83%E5%A3%B0%E9%9F%B33](https://www.aigei.com/s?type=sound&q=%E8%B7%B3%E8%B7%83%E5%A3%B0%E9%9F%B33)

---

# 游戏设计文档（GDD）中文版

[English](#game-design-document-gdd) | **中文**

### 目录

- [游戏概述](#游戏概述)
- [故事背景](#故事背景)
- [角色](#角色)
- [玩法与机制](#玩法与机制)
- [关卡与世界设计](#关卡与世界设计)
- [美术与音频](#美术与音频)
- [用户界面](#用户界面)
- [技术与工具](#技术与工具)
- [团队协作、时间线与任务分配](#团队协作时间线与任务分配)
- [可能的挑战](#可能的挑战)
- [参考资料](#参考资料)

### 游戏概述

本游戏是一款俯视视角（见上文 Figure 1）的 3D 厨房冒险游戏，玩家操控一只老鼠，尝试在危机四伏的厨房中生存。厨房里存在多种危险（陷阱、滚烫的炉灶）需要玩家躲避，玩家需要解开轻量的环境解谜、收集关键道具，最终抵达出口。老鼠可以找到能赋予一次性特殊能力的食物，也能与提供小型支线任务并给予特殊奖励的 NPC 互动。

本游戏属于带解谜子类型的动作冒险游戏，类似作品有《Untitled Goose Game》《Moss》（见上文 Figure 2）。我们把"赋予玩家一次性能力的道具"与玩法结合（见上文 Figure 3），更具策略性，再加上 NPC 任务，这些是本作的差异化亮点。

目标受众是喜欢可爱动物、轻度解谜与短时挑战的休闲玩家。游戏不含任何暴力或不当画面，因此适合各年龄段玩家。我们将其设计得便于与同学、低龄玩家进行测试。

独特卖点：
1. 基于道具的能力提升系统，给玩家不同的通关选择；
2. 拥有有趣叙事的可选 NPC 支线任务；
3. 快速、可重复游玩的体验。

### 故事背景

在一栋安静的房子里，一位骄傲的主人买下了世界上最顶级的奶酪——传说中的黄金奶酪。为了保护它，他小心翼翼地把它锁在家中最高层，藏在层层门锁与陷阱之后。

从墙壁的一道小缝隙里，一双发光的眼睛默默注视着——那是一只聪明的小老鼠，梦想着尝一口这传说中的奶酪。

为了抵达目标，老鼠必须一层层向上攀爬、解开谜题，并在每一关中存活下来。每一层都布满了巨大的厨房危险、棘手的平台，以及阻挡去路的意外 NPC。

最终，老鼠将面对终极挑战——守护着冰箱（黄金奶酪所在之处）的最后一道锁门。老鼠能否成功享用奶酪，还是被主人抓住，完全取决于玩家的技巧与勇气。

### 角色

**老鼠（玩家）**

一只大胆又惹人喜爱的"小偷"老鼠。它聪明机智，在危机四伏的厨房里长久生存，却始终梦想着尝一口藏在最高层的传说黄金奶酪。凭借好奇心与韧性，它勇敢地穿越陷阱与谜题，一扇门一扇门地朝梦想前进。旅途中，老鼠还会遇到藏在房子各处的其他老鼠。不过这些同伴只有在玩家完成特定任务或挑战（例如找回遗失的物品）后才会出手相助；一旦条件满足，它们便会协助主角进入新区域或解锁门。

### 玩法与机制

#### 玩家视角
游戏采用俯视的第三人称视角，玩家从主角（老鼠）上方俯瞰游戏世界。摄像机跟随老鼠移动，并根据其朝向轻微偏移，同时始终聚焦于周边环境，让玩家能清晰观察附近的陷阱、NPC 与奶酪。为便于把主角与其他 NPC 区分开，老鼠可以加上帽子或鞋子等易于辨识的特征。

#### 操作
玩家使用 **W、A、S、D** 键移动老鼠，**空格键**用于跳跃，**E** 键用于与物体互动（如推动物品、开门、与 NPC 对话、拾取道具或激活能力）。**方向键（上下左右）**用于在需要时调整摄像机角度。控制方案可在设置菜单中自定义。由于游戏不含战斗或复杂能力，重点在于探索，适合各年龄段玩家上手。

#### 关卡设计
游戏分为多个厨房主题关卡（如水槽、餐桌、冰箱）。尽管老鼠起始位置靠近奶酪和冰箱，但由于一连串障碍阻挡，它无法立刻抵达奶酪。每个关卡提供不同路线与环境挑战：
- **炉灶区**：滚烫的锅、刀具及其他厨具（可能很危险！）
- **餐桌**：复杂的布局与隐藏路径

玩家需要探索其他关卡来收集食物、获得分数，同时寻找赋予能力的特殊道具。完成所有关卡后，老鼠便能用这些能力克服障碍，最终抵达奶酪。游戏没有敌对生物，挑战来自于环境导航、解谜以及策略性的路径规划。

#### 评分系统
每个关卡都是老鼠练习并获得新能力的训练场，以抵达终极目标——传说奶酪。当老鼠抵达出口并激活开关时，该关卡即视为完成。

#### 核心机制
- **解谜元素**：踩压力板或激活按钮以生成或销毁物体。部分道具会赋予临时能力来辅助解谜，例如布丁可以提高跳跃高度。
- **NPC 互动**：友好的 NPC 通过对话与行动提供提示或支援。
- **特殊能力道具**：
  - **辣椒**：拾取后可融化障碍物。
  - **棒棒糖**：自动激活；赋予短暂无敌并免疫下一次受到的伤害。

#### 核心体验
- 一段聚焦探索与发现的非战斗冒险。
- 以时间与探索覆盖率衡量表现。
- 自动存档点系统：挑战失败后回到最近的存档点。
- 玩法机制与关卡设计紧密贴合真实厨房环境，增强沉浸感。

### 关卡与世界设计

本游戏设定在卡通风格的 3D 厨房环境中，玩家以俯视视角观察世界。摄像机始终跟随玩家的老鼠角色在厨房中移动、收集奶酪与解谜，画面随玩家移动平滑滚动。游戏由多个关卡组成，每关代表厨房的一个区域，如水槽、炉灶或储藏室。玩家使用方向键或手柄导航，操作直观。虽然没有小地图，但关卡规模适中且有清晰的视觉引导，易于探索。不同关卡可能包含不同的关键元素：如按钮、凳子等，老鼠会利用这些元素提升通关效率。

#### 关键元素
| 名称 | 物体类型 | 功能 / 作用 | 重要性 |
|------|---------|------------|--------|
| 奶酪 | 收集品 | 获得后即可直接获胜 | 重要 |
| 桌子 | 大型物体 | 不可移动，作为障碍 | - |
| 布丁 | 特殊道具 | 场景道具，提供临时解谜能力 | - |
| 辣椒 | 消耗品 | 拾取后获得能力（如融化障碍） | - |
| 棒棒糖 | 消耗品 | 提供护盾能力，受伤时自动激活，赋予短暂免疫 | - |
| 其他食物 | 消耗品 | 可拾取以获得分数或临时能力 | - |
| 热锅 | 危险物体 | 接触后造成伤害 | - |
| 可交互装置 | 装置 | 可交互以切换关卡 | - |
| 友好老鼠 | 友好 NPC | 无害，可提供提示或支援 | - |
| 老鼠（玩家） | 角色 | 玩家操控的主角 | 重要 |

#### 物理系统
游戏采用基础的平台跳跃物理系统。玩家角色可在地面平滑移动，并跳上桌子、杯子等高处物体。木箱等可推动物体具有简单的碰撞物理——可以推动、撞墙即停，但无法拉动。跳跃与下落包含重力模拟。

### 美术与音频

#### 美术风格
采用卡通化、幽默的美学。主要参考《猫和老鼠》与《超级马里奥》的美术风格，具有夸张诙谐的肢体语言与拟人化角色设计。配色以暖色调为主，营造温馨宜人的厨房氛围。造型采用基础几何形状以强调卡通趣味，纹理偏向 Q 版卡通风格、避免写实。锅具餐具等厨房元素采用夸张的"玩具质感"（橡胶质感的锅、光滑的台面），以避免过度压抑的写实感。角色采用幽默的设计元素，如大头小身与夸张表情。

#### 声音与音乐
- 采用夸张的卡通化音效（如气球爆裂声）来强化卡通美学。
- 背景音乐：主场景使用轻快愉悦的旋律，融入杯子碰撞等厨房元素；当玩家血量较低时，切换为紧张刺激、带有低沉心跳节奏的音乐。
- 为老鼠添加进食音效。由于游戏内所有道具都提供正面效果，玩家每次收集道具时都会播放欢快的"叮咚"声，强化奖励与满足感。
- 玩家受伤时添加低沉浑厚的音效，增强打击感并提升游戏过程中的投入度。
- 整体音效与音乐保持一致的诙谐卡通基调，与游戏美术风格完全契合。

### 用户界面
UI 设计采用极简风格并融入卡通元素。血条：以奶酪作为血条图标。主菜单：以厨房为背景的一只老鼠。暂停：半透明遮罩配圆角按钮，突出"继续游戏 / 重新开始 / 返回主菜单"。设置：音量、音乐开关。

### 技术与工具
- **Unity**：用于构建、测试与发布游戏的主要游戏引擎。
- **GitHub**：版本控制与协作平台，用于管理项目源码，便于团队追踪变更、分支开发与解决冲突。
- **Visual Studio Code**：轻量多用途的代码编辑器，用于编写与调试 C# 脚本。
- **Adobe Photoshop**：用于编辑与创作纹理、UI 元素、图标等 2D 资源。

### 团队协作、时间线与任务分配
我们使用 Trello 分配与管理任务，并每周两次通过 Zoom 召开团队会议，讨论问题与个人进度。详细项目时间线见上方英文版表格。

### 可能的挑战
一次性道具能力难以平衡：玩家可能用错位置，或我们给予过多能力导致冒险过于简单。支线任务需要复杂的逻辑，并需避免与主线流程冲突。存档与重置也是需要重点关注的点，需要找到合适的重启存档点，既不让玩家觉得繁琐又不至于重复劳累。

我们还在游戏时长与玩法机制上发现了一些难点。过于复杂的机制或设计不仅让编码过程更具挑战、耗时更多，也更难控制整体游玩时长。由于游戏时长不应超过 10 分钟，且我们无法假定玩家的技术水平；又因为游戏主要聚焦跳跃与解谜，无法像调整伤害/血量数值那样简单地动态调节难度，因此平衡必须谨慎调整。

### 参考资料
完整的资源、素材与参考链接见上方英文版的 References 部分。

