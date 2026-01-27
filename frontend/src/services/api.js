import axios from "axios";

const API_URL = "https://localhost:5001/api/cards"; // your .NET API

export const getCards = async () => {
  const res = await axios.get(API_URL);
  return res.data;
};

export const addCard = async (card) => {
  const res = await axios.post(API_URL, card);
  return res.data;
};
