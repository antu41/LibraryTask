import { useState } from "react";
import { createUser } from "../api";

interface Props {
  onCreated?: () => void;
}

const CreateUserForm: React.FC<Props> = ({ onCreated }) => {
  const [name, setName] = useState("");
  const [age, setAge] = useState(20);
  const [email, setEmail] = useState("");

  async function submit(e: React.FormEvent) {
    e.preventDefault();
    try {
      await createUser({ name, age: Number(age), email });
      setName("");
      setAge(20);
      setEmail("");
      onCreated?.();
    } catch (e) {
      console.error(e);
    }
  }

  return (
    <form onSubmit={submit} style={{ marginBottom: 12 }}>
      <input
        required
        placeholder="Name"
        value={name}
        onChange={(e) => setName(e.target.value)}
      />
      <input
        required
        type="number"
        placeholder="Age"
        value={age}
        onChange={(e) => setAge(Number(e.target.value))}
      />
      <input
        required
        placeholder="Email"
        value={email}
        onChange={(e) => setEmail(e.target.value)}
      />
      <button type="submit">Create</button>
    </form>
  );
};

export default CreateUserForm;
