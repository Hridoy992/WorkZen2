import jwt from 'jsonwebtoken'
import User from '../../frontend/src/models/User.js';

const verifyUser = async (req, res, next) => {
    try {
        const authHeader = req.headers.authorization
        if (!authHeader) {
            return res.status(401).json({ success: false, error: 'Token Not Provided' })
        }

        const parts = authHeader.split(' ')
        if (parts.length !== 2) {
            return res.status(401).json({ success: false, error: 'Invalid Authorization header' })
        }

        const token = parts[1]
        let decoded
        try {
            decoded = jwt.verify(token, process.env.JWT_SECRET)
        } catch (err) {
            return res.status(401).json({ success: false, error: 'Token Not Valid' })
        }

        const user = await User.findById({ _id: decoded._id }).select('-password')

        if (!user) {
            return res.status(401).json({ success: false, error: 'User not found' })
        }

        req.user = user
        next()
    } catch (error) {
        console.log(error.message)
        return res.status(500).json({ success: false, error: 'server error ' + (error.message || error) })
    }
}

export default verifyUser