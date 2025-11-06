# 游戏代码参考文件夹

此文件夹用于存放反编译的游戏代码，方便 AI 理解游戏逻辑。

## 如何反编译游戏 DLL

### 方法 1：使用 ILSpy（推荐）

1. **下载 ILSpy for macOS**
   - 访问：https://github.com/icsharpcode/AvaloniaILSpy/releases
   - 下载最新的 macOS 版本（.dmg 文件）
   - 安装后打开应用

2. **反编译游戏代码**
   - 在 ILSpy 中打开：
     ```
     ~/Library/Application Support/Steam/steamapps/common/Escape from Duckov/Duckov.app/Contents/Resources/Data/Managed/Assembly-CSharp.dll
     ```
   - 找到关键类（如 `CharacterMainControl`、`Duckov.Modding.ModBehaviour`）
   - 右键 → "Save Code" → 保存到此文件夹

3. **建议反编译的关键文件：**
   - `Assembly-CSharp.dll` - 游戏主逻辑
   - 任何 `Duckov` 相关的 DLL

### 方法 2：使用在线工具

访问：https://www.decompiler.com/
上传 DLL 文件即可在线反编译

### 方法 3：使用 Rider（你已经有了！）

1. 在 Rider 中打开此项目
2. 双击任何引用的 DLL（如 Assembly-CSharp）
3. Rider 会自动反编译并显示代码
4. 复制需要的类到此文件夹

## 使用建议

反编译后的代码仅用于**参考和学习**，不要包含在编译项目中。

在 `.csproj` 文件中已排除此文件夹，不会影响编译。



