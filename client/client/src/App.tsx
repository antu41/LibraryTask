import "./App.css";
import CreateUserForm from "./components/CreateUserForm";
import UsersTable from "./components/UsersTable";

function App() {
  return (
    <div style={{ padding: 20 }}>
      <h2>Users Demo</h2>
      <CreateUserForm onCreated={() => window.location.reload()} />
      <UsersTable />
    </div>
  );
}

export default App;
