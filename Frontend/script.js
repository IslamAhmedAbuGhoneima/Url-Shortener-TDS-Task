// Configuration
const API_BASE_URL = 'http://localhost:5000/api'; 
        
function showElement(id) {
    document.getElementById(id).classList.add('show');
}

function hideElement(id) {
    document.getElementById(id).classList.remove('show');
}

function showError(elementId, message) {
    const errorElement = document.getElementById(elementId);
    errorElement.textContent = message;
    errorElement.classList.add('show');
}

function hideError(elementId) {
    document.getElementById(elementId).classList.remove('show');
}

function showSuccess(message) {
    const successElement = document.getElementById('successMessage');
    successElement.textContent = message;
    successElement.classList.add('show');
    setTimeout(() => hideElement('successMessage'), 3000);
}

function formatDate(dateString) {
    if (!dateString) return 'Never';
    return new Date(dateString).toLocaleString();
}

// Shorten URL function
async function shortenUrl() {
    const originalUrl = document.getElementById('originalUrl').value.trim();
    
    // Validation
    if (!originalUrl) {
        showError('shortenError', 'Please enter a URL');
        return;
    }
    
    if (!isValidUrl(originalUrl)) {
        showError('shortenError', 'Please enter a valid URL (must start with http:// or https://)');
        return;
    }
    
    // Hide previous results and errors
    hideElement('shortenResult');
    hideError('shortenError');
    showElement('shortenLoading');
    
    try {
        const response = await fetch(`${API_BASE_URL}/url/shorten`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify(originalUrl)
        });
        
        if (!response.ok) {
            const errorData = await response.json();
            throw new Error(errorData.message || 'Failed to shorten URL');
        }
        
        const data = await response.json();
        
        // Display result
        document.getElementById('shortUrlDisplay').value = data.shortUrl;
        document.getElementById('createdAt').textContent = formatDate(data.createdAt);
        
        hideElement('shortenLoading');
        showElement('shortenResult');
        showSuccess('URL shortened successfully!');
        
    } catch (error) {
        hideElement('shortenLoading');
        showError('shortenError', error.message || 'An error occurred while shortening the URL');
    }
}

// Get URL statistics function
async function getUrlStats() {
    const shortCode = document.getElementById('shortCode').value.trim();
    
    if (!shortCode) {
        showError('statsError', 'Please enter a short code');
        return;
    }
    
    // Hide previous results and errors
    hideElement('statsResult');
    hideError('statsError');
    showElement('statsLoading');
    
    try {
        const response = await fetch(`${API_BASE_URL}/url/${shortCode}/stats`);
        
        if (!response.ok) {
            const errorData = await response.json();
            throw new Error(errorData.message || 'Failed to fetch statistics');
        }
        
        const data = await response.json();
        
        // Display statistics
        document.getElementById('statOriginalUrl').textContent = data.originalUrl;
        document.getElementById('statShortUrl').textContent = data.shortUrl;
        document.getElementById('statTotalVisits').textContent = data.totalVisits;
        document.getElementById('statCreatedAt').textContent = formatDate(data.createdAt);
        document.getElementById('statLastVisited').textContent = formatDate(data.lastVisited);
        
        hideElement('statsLoading');
        showElement('statsResult');
        
    } catch (error) {
        hideElement('statsLoading');
        showError('statsError', error.message || 'An error occurred while fetching statistics');
    }
}

// Redirect to URL functions
async function redirectToOriginalUrl() {
    const shortUrl = document.getElementById('shortUrlDisplay').value;
    if (shortUrl) {
        try{
            // Extract the short code from the full URL
            const shortCode = shortUrl.split('/').pop();
            // Redirect using your API's redirect endpoint
            const response = await fetch(`${API_BASE_URL}/Url/${shortCode}/redirect`);

            if (!response.ok) {
                const errorData = await response.json();
                throw new Error(errorData.message || 'Failed to fetch statistics');
            }
            const data = await response.json();
            window.open(data.originalUrl, '_blank');
        }
        catch(error){
            showError('redirectError', error.message || 'An error occurred while redirecting to the original URL');
        }
        
    }
}


// Copy to clipboard function
async function copyToClipboard() {
    const shortUrl = document.getElementById('shortUrlDisplay').value;
    
    try {
        await navigator.clipboard.writeText(shortUrl);
        showSuccess('Short URL copied to clipboard!');
        
        // Visual feedback on button
        const copyBtn = event.target;
        const originalText = copyBtn.textContent;
        copyBtn.textContent = 'Copied!';
        copyBtn.style.background = '#28a745';
        
        setTimeout(() => {
            copyBtn.textContent = originalText;
            copyBtn.style.background = '';
        }, 2000);
        
    } catch (error) {
        // Fallback for older browsers
        const shortUrlInput = document.getElementById('shortUrlDisplay');
        shortUrlInput.select();
        shortUrlInput.setSelectionRange(0, 99999);
        document.execCommand('copy');
        showSuccess('Short URL copied to clipboard!');
    }
}

// URL validation function
function isValidUrl(string) {
    try {
        new URL(string);
        return string.startsWith('http://') || string.startsWith('https://');
    } catch (_) {
        return false;
    }
}

// Event listeners
document.getElementById('originalUrl').addEventListener('keypress', function(event) {
    if (event.key === 'Enter') {
        shortenUrl();
    }
});

document.getElementById('shortCode').addEventListener('keypress', function(event) {
    if (event.key === 'Enter') {
        getUrlStats();
    }
});

// Clear errors when user starts typing
document.getElementById('originalUrl').addEventListener('input', function() {
    hideError('shortenError');
});

document.getElementById('shortCode').addEventListener('input', function() {
    hideError('statsError');
});