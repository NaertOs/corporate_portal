import { createContext, useContext, useEffect, useState } from 'react';
import { UserManager, WebStorageStateStore, User } from 'oidc-client-ts';

const authConfig = {
  authority: 'http://localhost',
  client_id: 'portal-frontend',
  redirect_uri: 'http://localhost:3000/signin-oidc',
  response_type: 'code',
  scope: 'openid profile testing-api',
  post_logout_redirect_uri: 'http://localhost:3000/',
  userStore: new WebStorageStateStore({ store: window.localStorage })
};

const userManager = new UserManager(authConfig);

type AuthContextType = {
  user: User | null;
  login: () => void;
  logout: () => void;
};

const AuthContext = createContext<AuthContextType | null>(null);

export const AuthProvider = ({ children }: { children: React.ReactNode }) => {
  const [user, setUser] = useState<User | null>(null);

  useEffect(() => {
    userManager.getUser().then(setUser);
    userManager.events.addUserLoaded(setUser);
  }, []);

  return (
    <AuthContext.Provider value={{
      user,
      login: () => userManager.signinRedirect(),
      logout: () => userManager.signoutRedirect()
    }}>
      {children}
    </AuthContext.Provider>
  );
};

export const useAuth = () => {
  const context = useContext(AuthContext);
  if (!context) throw new Error('useAuth must be used within AuthProvider');
  return context;
};