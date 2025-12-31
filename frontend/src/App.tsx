import { useAuth } from './auth';
import { useEffect, useState } from 'react';

function App() {
  const { user, login, logout } = useAuth();
  const [tests, setTests] = useState<any>(null);
  const [loading, setLoading] = useState(false);

  const loadTests = async () => {
    if (!user?.access_token) return;
    setLoading(true);
    try {
      const res = await fetch('/api/testing/tests', {
        headers: { Authorization: `Bearer ${user.access_token}` }
      });
      const data = await res.json();
      setTests(data);
    } catch (e) {
      console.error(e);
    } finally {
      setLoading(false);
    }
  };

  if (!user) {
    return (
      <div style={{ padding: 40 }}>
        <h1>Corporate Portal</h1>
        <button onClick={login} style={{ padding: '10px 20px', fontSize: '16px' }}>
          Login
        </button>
      </div>
    );
  }

  return (
    <div style={{ padding: 40 }}>
      <h1>Welcome, {user.profile.name || user.profile.email || user.profile.sub}!</h1>
      <button onClick={logout}>Logout</button>

      <div style={{ marginTop: 30 }}>
        <h2>Services</h2>
        <button onClick={loadTests} disabled={loading}>
          {loading ? 'Loading...' : 'Load Available Tests'}
        </button>
        {tests && (
          <pre style={{ background: '#f5f5f5', padding: 15, marginTop: 15 }}>
            {JSON.stringify(tests, null, 2)}
          </pre>
        )}
      </div>
    </div>
  );
}

export default App;