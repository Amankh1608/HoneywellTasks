import { useState } from 'react'
import heroImg from './assets/hero.png'
import reactLogo from './assets/react.svg'
import viteLogo from './assets/vite.svg'
import './App.css'
import IssueBoard from './components/IssueBoard.component'
import { loadIssues } from './services/issueBoard.service'

function App() {
  const [count, setCount] = useState(0)

  return (
    <>
      return (
        <IssueBoard loadIssues={loadIssues} />
    );
    </>
  )
}

export default App
