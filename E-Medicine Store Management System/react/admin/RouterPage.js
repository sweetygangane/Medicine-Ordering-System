import React from 'react';
import {BrowserRouter as Router,Routes,Route} from 'ract-router-dom';
import Login from './Login';
import Registration from './Registration';
import Registration from './reactDashboard';
import Orders from './reactOrders';
import Profile from './reactProfile';
import Cart from './reactCart';
import CustomerList from './CustomerList';
import AdminDashboard from './AdminDashboard';
import AdminOrders from './AdminOrders';

export default function Dashboard() {
    return (
        <Router>
            <Routes>
                <Route path='/' element={<Login/>}/>
                <Route path='/registration' element={<Registration/>}/>
                <Route path='/dashboard' element={<Dashboard/>}/>
                <Route path='/myorders' element={<Orders/>}/>
                <Route path='/profile' element={<Profile/>}/>
                <Route path='/cart' element={<Cart/>}/>
                <Route path='/admindashboard' element={<AdminDashboard/>}/>
                     <Route path='/adminorders' element={<AdminOrders/>}/>
                          <Route path='/customers' element={<CustomerList/>}/>
                               <Route path='/medicines' element={<Medicine/>}/>
            </Routes>
        </Router>
    );
}