import React, { useEffect, useState } from "react";
import { getCards } from "../services/api";

export default function CardList() {
  const [cards, setCards] = useState([]);

  useEffect(() => {
    getCards().then(setCards);
  }, []);

  return (
    <div>
      <h2>Card Collection</h2>
      <ul>
        {cards.map(card => (
          <li key={card.id}>{card.name} ({card.ink})</li>
        ))}
      </ul>
    </div>
  );
}
