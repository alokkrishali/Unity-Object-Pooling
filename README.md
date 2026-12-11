# Unity Object Pooling

A simple and reusable **Object Pooling System for Unity**, designed to improve game performance by reusing objects instead of repeatedly creating and destroying them.

Object pooling is a commonly used optimization technique in game development. It helps reduce unnecessary memory allocations, minimize garbage collection (GC) overhead, and improve runtime performance, especially in games where objects are frequently spawned and removed.

This project demonstrates how to implement an object pooling system in Unity using C# and a Queue-based approach. It includes a practical example of managing reusable objects, such as bullets, which can be spawned and returned to the pool during gameplay.

Whether you are a beginner learning Unity or an experienced developer looking for a simple object pooling implementation, this project can help you understand and implement the pattern in your own games.

---

## 📌 Table of Contents

- [Overview](#-overview)
- [Why Use Object Pooling?](#-why-use-object-pooling)
- [Features](#-features)
- [How Object Pooling Works](#-how-object-pooling-works)
- [Project Structure](#-project-structure)
- [Getting Started](#-getting-started)
- [How to Use](#-how-to-use)
- [Example: Bullet Object Pooling](#-example-bullet-object-pooling)
- [Advantages](#-advantages)
- [Use Cases](#-use-cases)
- [Best Practices](#-best-practices)
- [Requirements](#-requirements)
- [Future Improvements](#-future-improvements)
- [Contributing](#-contributing)
- [Author](#-author)
- [License](#-license)

---

## 🎮 Overview

In Unity, we commonly use `Instantiate()` to create GameObjects and `Destroy()` to remove them.

This approach works perfectly for objects that are created occasionally. However, when a game frequently creates and destroys objects, such as bullets, enemies, explosions, coins, and particle effects, it can introduce unnecessary performance overhead.

Object Pooling solves this problem by creating a collection of objects in advance and reusing them whenever required.

Instead of destroying an object after its use, we deactivate it and return it to the pool. When the object is needed again, we retrieve it from the pool and activate it.

This project provides a practical implementation of this concept using Unity and C#.

## 🤔 Why Use Object Pooling?

Consider a shooting game where the player continuously fires bullets.

Without object pooling:

1. A new bullet is instantiated whenever the player shoots.
2. The bullet moves through the scene.
3. Once it hits an enemy or reaches its destination, it gets destroyed.
4. The process repeats every time the player shoots.

Repeated instantiation and destruction can introduce unnecessary CPU and memory management overhead.

With object pooling:

1. A predefined number of bullets are created at the beginning.
2. When the player shoots, an inactive bullet is retrieved from the pool.
3. The bullet is activated and used in gameplay.
4. Once the bullet is no longer needed, it is deactivated and returned to the pool.
5. The same bullet can be reused again.

This reduces the need for repeated object creation and destruction.

## ✨ Features

- **Pre-initialized Objects:** Create a predefined number of objects before gameplay.
- **Queue-Based Pooling:** Uses a Queue to manage reusable objects.
- **Object Reusability:** Reuse previously created GameObjects instead of repeatedly instantiating them.
- **Easy Object Retrieval:** Get an available object from the pool whenever required.
- **Object Recycling:** Return inactive or unused objects to the pool.
- **Reusable Implementation:** Suitable for bullets and other frequently spawned GameObjects.
- **Beginner-Friendly Code:** Simple C# implementation that is easy to understand and extend.

## ⚙️ How Object Pooling Works

The pooling system follows a simple lifecycle:

**1. Initialization**

When the pooling manager initializes, it creates the required number of objects and stores them in a Queue.

**2. Get Object**

Whenever an object is needed, the manager retrieves an available object from the Queue and activates it.

**3. Use Object**

The retrieved object performs its intended functionality. For example, a bullet moves forward and detects collisions.

**4. Return Object**

Once the object completes its functionality, it is deactivated and returned to the Queue.

**5. Reuse Object**

The next time an object is required, the manager provides an available object from the existing pool.

### Object Pooling Workflow

```text
       Initialize Pool
              |
              v
     Create Predefined Objects
              |
              v
       Store in Queue
              |
              v
       Get Object from Pool
              |
              v
        Activate Object
              |
              v
        Use During Gameplay
              |
              v
       Object No Longer Needed
              |
              v
        Deactivate Object
              |
              v
        Return to Queue
              |
              v
        Ready for Reuse
```

## 📂 Project Structure

The repository contains a Unity project with the following main directories:

```text
Unity-Object-Pooling/
│
├── Assets/
│   ├── Scripts/
│   │   ├── **Object Pooling Scripts**
│   │   └── **Example Scripts**
│   │
│   ├── Prefabs/
│   │   └── **Example Prefabs**
│   │
│   ├── Scenes/
│   │   └── **Demo Scene**
│   │
│   └── **Other Assets**
│
├── Packages/
│
├── ProjectSettings/
│
└── README.md
```

*Note: Update the example folder and script names above to match the actual files in your repository.*

## 🚀 Getting Started

Follow these steps to get the project running in Unity.

### 1. Clone the Repository

Open your terminal and execute:

```bash
git clone https://github.com/alokkrishali/Unity-Object-Pooling.git
```

### 2. Open the Project in Unity

1. Open Unity Hub.
2. Select **Add Project from Disk**.
3. Navigate to the cloned repository.
4. Select the project folder.
5. Open it using a compatible Unity Editor version.

### 3. Explore the Project

Once the project opens:

1. Navigate to the Assets folder.
2. Explore the object pooling scripts.
3. Open the example scene.
4. Run the scene to understand how objects are retrieved and reused.

## 🛠️ How to Use

The general workflow for using this pooling system is straightforward.

### Step 1: Create the Pooling Manager

Add the object pooling manager to your Unity scene.

The manager is responsible for:

- Initializing the object pool.
- Creating the predefined number of objects.
- Maintaining the Queue of available objects.
- Providing objects when requested.
- Accepting objects when they are no longer needed.

### Step 2: Configure the Pool

Assign the required prefab and configure the initial pool size.

For example:

| Property | Description |
|---|---|
| Prefab | GameObject that needs to be pooled |
| Initial Pool Size | Number of objects to create initially |
| Pool Container | Optional parent for organizing pooled objects |

### Step 3: Retrieve an Object

Whenever you need an object, request it from the pooling manager rather than calling `Instantiate()` repeatedly.

### Step 4: Return the Object

Once the object is no longer required, deactivate it and return it to the pooling manager instead of calling `Destroy()`.

---

## 🔫 Example: Bullet Object Pooling

A shooting game is a good example of where object pooling can be useful.

Imagine a player firing hundreds of bullets during gameplay.

Instead of creating a new bullet every time the player shoots, we can create a fixed number of bullet objects and reuse them.

### Without Object Pooling

```csharp
GameObject bullet = Instantiate(
    bulletPrefab,
    spawnPosition,
    spawnRotation
);

// Destroy after use
Destroy(bullet);
```

### With Object Pooling

```csharp
// Get an available bullet
GameObject bullet = poolingManager.GetObject();

// Use the bullet during gameplay

// Return it to the pool after use
poolingManager.ReturnObject(bullet);
```

*Note: Replace these example method names with the exact method names implemented in this repository.*

This approach avoids repeatedly creating and destroying the same type of GameObject.

### Example Use Cases

- Bullet spawning in shooting games.
- Enemy spawning in survival games.
- Coin collection systems.
- Explosion and particle effects.
- Damage indicators and floating text.
- Frequently displayed UI elements.

## ⚡ Advantages of Object Pooling

| Advantage | Explanation |
|---|---|
| Reduced Instantiation | Avoids repeatedly creating GameObjects. |
| Reduced Destruction | Reuses existing objects instead of destroying them. |
| Less GC Pressure | Can reduce garbage collection overhead associated with repeated allocations. |
| Better Performance Consistency | Helps avoid unnecessary runtime spikes caused by frequent object creation and destruction. |
| Reusability | Allows objects to be reused throughout gameplay. |
| Scalability | Useful for games with many frequently spawned objects. |

**Important:** Object pooling does not automatically make every game faster. Its benefits depend on the type of objects, spawning frequency, pool size, and overall implementation. Profile your game to measure the actual performance improvement.

## 💡 Best Practices

When implementing object pooling in Unity, keep the following points in mind:

1. **Choose an Appropriate Pool Size:** Avoid creating too many objects unnecessarily. Start with a reasonable initial pool size based on gameplay requirements.

2. **Reset Objects Before Reuse:** Reset position, rotation, velocity, health, timers, and other relevant properties before reusing an object.

3. **Avoid Unnecessary Instantiation:** Use the pool for objects that are spawned and removed frequently.

4. **Handle Empty Pools:** Decide what should happen when all pooled objects are currently in use. You can expand the pool or handle the situation according to your game's requirements.

5. **Manage Object Activation:** Ensure objects are properly activated when retrieved and deactivated when returned.

6. **Test on Target Platforms:** Always profile performance on the devices you intend to support, particularly mobile devices.

## 📋 Requirements

- Unity: **6+**
- Programming Language: C#
- Development Environment: Unity Editor

## 🔮 Future Improvements

Some possible enhancements for this object pooling system include:

- Dynamic pool expansion when all objects are in use.
- Support for multiple prefab pools.
- Generic object pooling for non-GameObject classes.
- Pool size limits and overflow handling.
- Object lifecycle callbacks for initialization and cleanup.
- Performance benchmarking against regular Instantiate and Destroy operations.
- Inspector-based pool configuration.

## 🤝 Contributing

Contributions, suggestions, and improvements are welcome!

If you find a bug or have an idea to improve this project:

1. Fork this repository.
2. Create a new branch.
3. Implement your changes.
4. Submit a Pull Request with a clear description of your improvements.

You can also open an issue to report bugs or suggest new features.

## 👨‍💻 Author

**Alok Krishali**

Senior Software Engineer | Senior Game Developer

I have been working in game development for 10+ Years, primarily focusing on Unity, C#, mobile games, WebGL and IOS and cross-platform game development.

I enjoy sharing practical game development knowledge, reusable code, and useful resources with the developer community.

### Connect With Me

- **Website:** [Alok Krishali](https://alokkrishali.com/)
- **GitHub:** https://github.com/alokkrishali
- **LinkedIn:** **[Alok Krishali](https://www.linkedin.com/in/alokkrishali/)**
- **Email:** **alokkrishali@rediffmail.com**
- **Portfolio:** **[Games by Alok](https://games.alokkrishali.com/)**

For Unity development questions, suggestions, or collaboration opportunities, feel free to reach out!

## ⭐ Support the Project

If you find this project helpful:

- Give this repository a ⭐ Star.
- Fork it and use it in your Unity projects.
- Share it with other Unity developers.
- Report issues or suggest improvements.

Your support and feedback are always appreciated!

**Happy Game Development! 🎮**
