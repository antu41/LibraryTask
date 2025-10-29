import axios from 'axios';


const api = axios.create({ baseURL: import.meta.env.VITE_API_URL || 'https://localhost:5001' });


export interface User {
id: string;
name: string;
age: number;
email: string;
timeStamp: string;
}


export const fetchUsers = async (): Promise<User[]> => (await api.get('/users/fetch-users')).data;
export const createUser = async (payload: Omit<User, 'id' | 'timeStamp'>): Promise<User> =>
(await api.post('/users/create-user', payload)).data;
export const createBulk = async () => (await api.post('/users/create-bulk-users')).data;