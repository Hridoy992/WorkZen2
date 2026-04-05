import express from 'express'
import cors from 'cors'
import authRouter from './routes/auth.js'
import departmentRouter from './routes/department.js'
import employeeRouter from './routes/employee.js'
import salaryRouter from './routes/salary.js'
import leaveRouter from './routes/leave.js'
import settingRouter from './routes/setting.js'
import attendanceRouter from './routes/attendance.js'
import dashboardRouter from './routes/dashboard.js'
import connectToDatabase from './db/db.js'
import mongoose from 'mongoose'

const app = express()
const CLIENT_ORIGIN = process.env.CLIENT_ORIGIN || 'http://localhost:5173'
app.use(cors({ origin: CLIENT_ORIGIN, credentials: true }))
app.options('*', cors({ origin: CLIENT_ORIGIN, credentials: true }))
// Fallback header for development: ensure browser sees CORS header even on errors
app.use((req, res, next) => {
    res.header('Access-Control-Allow-Origin', CLIENT_ORIGIN);
    res.header('Access-Control-Allow-Credentials', 'true');
    res.header('Access-Control-Allow-Headers', 'Origin, X-Requested-With, Content-Type, Accept, Authorization');
    res.header('Access-Control-Allow-Methods', 'GET, POST, PUT, DELETE, OPTIONS');
    if (req.method === 'OPTIONS') return res.sendStatus(200);
    next();
})
app.use(express.json())
app.use(express.static('public/uploads'))
app.use('/api/auth', authRouter)
app.use('/api/department', departmentRouter)
app.use('/api/employee', employeeRouter)
app.use('/api/salary', salaryRouter)
app.use('/api/leave', leaveRouter)
app.use('/api/setting', settingRouter)
app.use('/api/attendance', attendanceRouter)
app.use('/api/dashboard', dashboardRouter)

const startServer = async () => {
    try {
        await connectToDatabase()
    } catch (err) {
        console.error('Failed to connect to MongoDB. Exiting.');
        process.exit(1);
    }

    // ensure collections exist (create empty collections if missing)
    try {
        const collectionsToEnsure = [
            'users',
            'departments',
            'employees',
            'leaves',
            'salaries',
            'attendances'
        ];
        const db = mongoose.connection.db;
        const existing = await db.listCollections().toArray();
        const existingNames = existing.map(c => c.name);
        for (const name of collectionsToEnsure) {
            if (!existingNames.includes(name)) {
                await db.createCollection(name);
                console.log(`Created missing collection: ${name}`);
            }
        }
    } catch (e) {
        console.error('Error ensuring collections:', e.message || e);
    }

    const PORT = parseInt(process.env.PORT, 10) || 5000
    const server = app.listen(PORT, () => {
        console.log(`Server is Running on port ${PORT}`)
    })

    server.on('error', (err) => {
        if (err && err.code === 'EADDRINUSE') {
            console.error(`Port ${PORT} is already in use.`)
            process.exit(1)
        }
        console.error('Server error:', err)
    })

    const gracefulShutdown = async () => {
        console.log('Shutting down server...')
        server.close(() => {
            console.log('HTTP server closed.')
        })
        try {
            await mongoose.disconnect()
            console.log('MongoDB disconnected.')
        } catch (e) {
            console.error('Error during MongoDB disconnect:', e)
        }
        process.exit(0)
    }

    process.on('SIGINT', gracefulShutdown)
    process.on('SIGTERM', gracefulShutdown)
}

startServer()
