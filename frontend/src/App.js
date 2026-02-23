import React, { useEffect, useState } from "react";

const catalogServiceUrl = process.env.REACT_APP_CATALOG_SERVICE_URL;
const inventoryServiceUrl = process.env.REACT_APP_INVENTORY_SERVICE_URL;

function App()
{
  const [catalog, setCatalog] = useState([]);
  const [inventory, setInventory] = useState([]);
  const [userId, setUserId] = useState(""); // сюда будешь вставлять Guid
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");

  // грузим каталог при старте
  useEffect(() =>
  {
    loadCatalog();
  }, []);

  async function loadCatalog()
  {
    try
    {
      setError("");
      const response = await fetch(`${catalogServiceUrl}/items`);
      if (!response.ok)
      {
        throw new Error(`Catalog error: ${response.status}`);
      }
      const data = await response.json();
      setCatalog(data);
    } catch (e)
    {
      console.error(e);
      setError("Не удалось загрузить каталог");
    }
  }

  async function loadInventory()
  {
    if (!userId)
    {
      setError("Сначала укажи userId (Guid)");
      return;
    }

    try
    {
      setError("");
      setLoading(true);
      const response = await fetch(
        `${inventoryServiceUrl}/items?userId=${userId}`
      );
      if (!response.ok)
      {
        throw new Error(`Inventory error: ${response.status}`);
      }
      const data = await response.json();
      setInventory(data);
    } catch (e)
    {
      console.error(e);
      setError("Не удалось загрузить инвентарь");
    } finally
    {
      setLoading(false);
    }
  }

  async function grantItem(catalogItemId)
  {
    if (!userId)
    {
      setError("Сначала укажи userId (Guid)");
      return;
    }

    try
    {
      setError("");
      setLoading(true);
      const body = {
        userId: userId,
        catalogItemId: catalogItemId,
        quantity: 1,
      };

      const response = await fetch(`${inventoryServiceUrl}/items`, {
        method: "POST",
        headers: {
          "Content-Type": "application/json",
        },
        body: JSON.stringify(body),
      });

      if (!response.ok)
      {
        throw new Error(`Grant error: ${response.status}`);
      }

      // после успешной покупки перезагружаем инвентарь
      await loadInventory();
    } catch (e)
    {
      console.error(e);
      setError("Не удалось выдать предмет");
    } finally
    {
      setLoading(false);
    }
  }

  return (
    <div style={{ padding: "20px", fontFamily: "sans-serif" }}>
      <h1>Play Economy Frontend (лайт версия)</h1>

      <section style={{ marginBottom: "20px" }}>
        <label>
          UserId (Guid):
          <input
            type="text"
            value={userId}
            onChange={(e) => setUserId(e.target.value)}
            style={{ marginLeft: "10px", width: "420px" }}
          />
        </label>
        <button onClick={loadInventory} style={{ marginLeft: "10px" }}>
          Загрузить инвентарь
        </button>
      </section>

      {loading && <p>Загружаем...</p>}
      {error && <p style={{ color: "red" }}>{error}</p>}

      <div style={{ display: "flex", gap: "40px", alignItems: "flex-start" }}>
        {/* Каталог */}
        <section style={{ flex: 1 }}>
          <h2>Каталог</h2>
          {catalog.length === 0 && <p>Каталог пуст или не загружен.</p>}
          <ul>
            {catalog.map((item) => (
              <li key={item.id} style={{ marginBottom: "8px" }}>
                <strong>{item.name}</strong> — {item.description}{" "}
                <button
                  onClick={() => grantItem(item.id)}
                  style={{ marginLeft: "10px" }}
                >
                  Купить / Выдать
                </button>
              </li>
            ))}
          </ul>
        </section>

        {/* Инвентарь */}
        <section style={{ flex: 1 }}>
          <h2>Инвентарь пользователя</h2>
          {inventory.length === 0 && <p>Пока пусто.</p>}
          <ul>
            {inventory.map((item) => (
              <li key={item.catalogItemId} style={{ marginBottom: "8px" }}>
                <strong>{item.name}</strong> — количество: {item.quantity}
              </li>
            ))}
          </ul>
        </section>
      </div>
    </div>
  );
}

export default App;
